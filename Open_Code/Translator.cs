using System;
using System.Collections.Generic;
using HarmonyLib;
using MelonLoader;
using TMPro;
using UnityEngine;
using UnityEngine.TextCore.LowLevel;
using UnityEngine.UI;
using GHPC;
using GHPC.UI;

namespace GHPC_Russian
{
    /// <summary>
    /// Replaces English UI text with the Russian text from the dictionary.
    /// Works in two ways: a hook on every text assignment, and a full sweep of live texts.
    /// </summary>
    internal static class Translator
    {
        private static bool _busy;
        internal static void SetBusy(bool v) { _busy = v; }
        private static readonly HashSet<TMP_FontAsset> FixedFonts = new HashSet<TMP_FontAsset>();
        private static bool _fontsReady;
        private static bool _langSwitchMoved;
        private static TMP_FontAsset _donor;
        private static readonly HashSet<string> LoggedMissing = new HashSet<string>();
        private static int _missLogs;

        private static bool HasCyrillic(string s)
        {
            for (int i = 0; i < s.Length; i++)
            {
                char c = s[i];
                if ((c >= '\u0400' && c <= '\u04FF') || (c >= '\u0500' && c <= '\u052F')) return true;
            }
            return false;
        }

        internal static void Install()
        {
            try
            {
                HarmonyLib.Harmony h = new HarmonyLib.Harmony("ghpc.russian.localization");
                h.PatchAll(typeof(Translator).Assembly);
                MelonLogger.Msg("[GHPC_Russian] text hooks installed");
            }
            catch (Exception e)
            {
                MelonLogger.Error("[GHPC_Russian] hook install failed: " + e);
            }
        }

        private static bool IsBrandTitle(string s)
        {
            string x = s;
            while (x.StartsWith("- ") || x.StartsWith("  ") || x.StartsWith(" ")) x = x.Substring(x.StartsWith("  ") ? 2 : 1);
            x = x.Trim();
            return x == "Gunner, HEAT, PC!";
        }

        private static bool IsMessageQueue(TMP_Text t)
        {
            if (t == null) return false;
            try { return t.GetComponentInParent<GHPC.UI.Hud.TextMessageQueue>() != null; }
            catch { return false; }
        }

        internal static string TranslateFor(TMP_Text t, string s)
        {
            // radio subtitles translate the call; the title in menus stays in English
            if (IsBrandTitle(s))
                return IsMessageQueue(t) ? "Наводчик, кумулятивный, БТР!" : s;
            return Ru.Enabled ? Ru.Translate(s) : Ru.TranslateBack(s);
        }

        /// <summary>Swap one text if a translation exists. Safe against recursion.</summary>
        internal static void Apply(ref bool changed, string original, Action<string> set, TMP_Text ctx = null)
        {
            if (_busy || string.IsNullOrEmpty(original)) return;
            // radio subtitles translate the call; the title in menus stays in English
            if (IsBrandTitle(original))
            {
                if (IsMessageQueue(ctx))
                {
                    const string ruTitle = "Наводчик, кумулятивный, БТР!";
                    if (ruTitle != original)
                    {
                        _busy = true;
                        try { set(ruTitle); }
                        finally { _busy = false; }
                        changed = true;
                    }
                }
                return;
            }
            if (!Ru.Enabled) return;
            if (!Ru.Enabled)
            {
                string back = Ru.TranslateBack(original);
                if (back == original) return;
                _busy = true;
                try { set(back); }
                finally { _busy = false; }
                changed = true;
                return;
            }
            string ru = Ru.Translate(original);
            if (ru == original) return;
            _busy = true;
            try { set(ru); }
            finally { _busy = false; }
            changed = true;
        }

        private static string Normalize(string s)
        {
            return s.Replace("\r\n", "\n").Replace('\r', '\n');
        }


        internal static bool IsMainMenuPublic(Transform t)
        {
            return IsMainMenu(t);
        }

        private static bool IsMainMenu(Transform t)
        {
            if (t != null)
            {
                try
                {
                    string sc = t.gameObject.scene.name;
                    if (!string.IsNullOrEmpty(sc) && sc.ToLowerInvariant().Contains("menu")) return true;
                }
                catch { }
            }
            while (t != null)
            {
                string n = t.name.ToLowerInvariant();
                if (n.Contains("main")) return true;
                t = t.parent;
            }
            return false;
        }

        internal static string MainMenuLabel(string original)
        {
            if (!Ru.Enabled)
            {
                if (original == "Настройки") return "Settings";
                if (original == "ОПЦИИ:") return "Settings:";
                return null;
            }
            if (original == "Settings") return "Настройки";
            if (original == "Settings:") return "ОПЦИИ:";
            return null;
        }

        private static void TranslateObject(TMP_Text t)
        {
            string cur = t.text;
            if (string.IsNullOrEmpty(cur)) return;
            string mm = MainMenuLabel(cur);
            if (mm != null && IsMainMenu(t.transform))
            {
                if (mm != cur)
                {
                    _busy = true;
                    try { t.text = mm; EnsureGlyphs(t, mm); }
                    finally { _busy = false; }
                }
                return;
            }
            string next = TranslateFor(t, cur);
            if (next == cur)
            {
                if (Ru.Enabled && cur.Length > 20 && cur.IndexOf(' ') >= 0 && _missLogs < 120 && LoggedMissing.Add(cur) && !HasCyrillic(cur))
                {
                    _missLogs++;
                    MelonLogger.Msg("[GHPC_Russian] без перевода: " + cur.Replace("\n", "\\n"));
                }
                return;
            }
            _busy = true;
            try
            {
                t.text = next;
                EnsureGlyphs(t, next);
            }
            finally { _busy = false; }
        }

        private static void EnsureGlyphs(TMP_Text t, string text)
        {
            TMP_FontAsset font = t.font;
            if (font == null) return;
            if (!FixedFonts.Contains(font)) PrepareFonts();
        }

        /// <summary>
        /// Game fonts have small atlases. After a few Cyrillic strings the atlas is
        /// full and new letters come out as empty boxes. Fill every font with all
        /// letters of the dictionary, allow the atlas to grow, and give each font a
        /// fallback asset that has every letter.
        /// </summary>
        internal static void PrepareFonts()
        {
            TMP_FontAsset[] all;
            try { all = Resources.FindObjectsOfTypeAll<TMP_FontAsset>(); }
            catch { return; }
            if (all == null || all.Length == 0) return;

            string chars = Ru.AllCharacters();
            if (string.IsNullOrEmpty(chars)) return;

            if (_donor == null)
            {
                _donor = FindDonor(all, chars);
                if (_donor == null) return;
            }

            bool changed = false;
            for (int i = 0; i < all.Length; i++)
            {
                TMP_FontAsset f = all[i];
                if (f == null || FixedFonts.Contains(f)) continue;
                FixedFonts.Add(f);
                if (f == _donor) continue;
                try
                {
                    if (f.fallbackFontAssetTable == null)
                        f.fallbackFontAssetTable = new List<TMP_FontAsset>();
                    if (!f.fallbackFontAssetTable.Contains(_donor))
                    {
                        f.fallbackFontAssetTable.Add(_donor);
                        changed = true;
                    }
                }
                catch (Exception e)
                {
                    MelonLogger.Warning("[GHPC_Russian] fallback font failed: " + e.Message);
                }
            }
            if (changed) RefreshAll();
        }

        /// <summary>Pick a font that can hold all Russian letters, and fill it.</summary>
        private static TMP_FontAsset FindDonor(TMP_FontAsset[] all, string chars)
        {
            TMP_FontAsset best = null;
            for (int i = 0; i < all.Length; i++)
            {
                TMP_FontAsset f = all[i];
                if (f == null) continue;
                if (!FillFont(f, chars)) continue;
                if (best == null) best = f;
                if (f.name != null && f.name.IndexOf("Liberation", StringComparison.OrdinalIgnoreCase) >= 0)
                    return f;
            }
            if (best != null) return best;

            // No game font can hold Russian letters: build one from a system font.
            try
            {
                Font os = Font.CreateDynamicFontFromOSFont(new string[] { "Segoe UI", "Arial", "Tahoma" }, 90);
                if (os == null) return null;
                TMP_FontAsset made = TMP_FontAsset.CreateFontAsset(os, 90, 8, GlyphRenderMode.SDFAA, 1024, 1024, AtlasPopulationMode.Dynamic, true);
                if (made == null) return null;
                made.name = "GHPC_Russian_Safety";
                if (!FillFont(made, chars)) return null;
                MelonLogger.Msg("[GHPC_Russian] резервный шрифт из системы: " + os.name);
                return made;
            }
            catch (Exception e)
            {
                MelonLogger.Warning("[GHPC_Russian] резервный шрифт не создан: " + e.Message);
                return null;
            }
        }

        /// <summary>Add every letter to a dynamic font. Returns true if the font now has them all.</summary>
        private static bool FillFont(TMP_FontAsset f, string chars)
        {
            try
            {
                if (f.atlasPopulationMode != AtlasPopulationMode.Dynamic) return false;
                f.isMultiAtlasTexturesEnabled = true;
                string missing;
                f.TryAddCharacters(chars, out missing);
                if (!string.IsNullOrEmpty(missing))
                {
                    if (LoggedMissing.Add(f.name + ":" + missing))
                        MelonLogger.Warning("[GHPC_Russian] шрифт " + f.name + " не принял буквы: " + missing);
                    return false;
                }
                return true;
            }
            catch (Exception e)
            {
                MelonLogger.Warning("[GHPC_Russian] шрифт " + f.name + ": " + e.Message);
                return false;
            }
        }

        private static void RefreshAll()
        {
            TMP_Text[] tmp;
            try { tmp = Resources.FindObjectsOfTypeAll<TMP_Text>(); }
            catch { return; }
            if (tmp == null) return;
            for (int i = 0; i < tmp.Length; i++)
            {
                if (tmp[i] == null) continue;
                try { tmp[i].SetAllDirty(); tmp[i].ForceMeshUpdate(); }
                catch { }
            }
        }

        /// <summary>Translate text that is already on screen, including hidden panels.</summary>
        internal static void Sweep()
        {
            if (!_fontsReady)
            {
                try { PrepareFonts(); _fontsReady = true; }
                catch (Exception e) { MelonLogger.Warning("[GHPC_Russian] fonts: " + e.Message); }
            }

            TMP_Text[] tmp;
            try { tmp = Resources.FindObjectsOfTypeAll<TMP_Text>(); }
            catch { tmp = null; }

            if (tmp != null)
            {
                for (int i = 0; i < tmp.Length; i++)
                {
                    TMP_Text t = tmp[i];
                    if (t == null) continue;
                    try { TranslateObject(t); }
                    catch (Exception e) { MelonLogger.Warning("[GHPC_Russian] sweep: " + e.Message); }
                }
            }

            Text[] legacy;
            try { legacy = Resources.FindObjectsOfTypeAll<Text>(); }
            catch { legacy = null; }

            if (!_langSwitchMoved && legacy != null)
            {
                for (int li = 0; li < legacy.Length; li++)
                {
                    Text lt = legacy[li];
                    if (lt == null || lt.gameObject == null || !lt.gameObject.name.StartsWith("Lang_")) continue;
                    RectTransform parentRt = lt.transform.parent as RectTransform;
                    if (parentRt == null) continue;
                    RectTransform childRt = lt.rectTransform;
                    if (childRt == null) continue;
                    Vector2 cp = childRt.anchoredPosition;
                    float nx = lt.gameObject.name.Contains("Русский") ? 1560f : 1686f;
                    float ny = 26f;
                    childRt.anchoredPosition = new Vector2(nx, ny);
                    MelonLogger.Msg("[GHPC_Russian] lang child moved: " + lt.gameObject.name + " from " + cp + " to " + childRt.anchoredPosition);
                    _langSwitchMoved = true;
                    MelonLogger.Msg("[GHPC_Russian] language switcher moved down");
                }
            }

            if (legacy != null)
            {
                for (int i = 0; i < legacy.Length; i++)
                {
                    Text t = legacy[i];
                    if (t == null) continue;
                    string cur = t.text;
                    if (string.IsNullOrEmpty(cur)) continue;
                    string next = Ru.Enabled ? Ru.Translate(cur) : Ru.TranslateBack(cur);
                    if (next == cur) continue;
                    _busy = true;
                    try { t.text = next; }
                    finally { _busy = false; }
                }
            }
        }
    }

    [HarmonyPatch(typeof(TMP_Text), "set_text", new Type[] { typeof(string) })]
    internal static class PatchTmpText
    {
        private static void Postfix(TMP_Text __instance, string value)
        {
            string mm = Translator.MainMenuLabel(value);
            if (mm != null && Translator.IsMainMenuPublic(__instance.transform))
            {
                if (mm != __instance.text)
                {
                    Translator.SetBusy(true);
                    try { __instance.text = mm; }
                    finally { Translator.SetBusy(false); }
                }
                return;
            }
            bool changed = false;
            Translator.Apply(ref changed, value, delegate(string v) { __instance.text = v; }, __instance);
        }
    }

    [HarmonyPatch(typeof(TMP_Text), "SetText", new Type[] { typeof(string), typeof(bool) })]
    internal static class PatchTmpSetTextSync
    {
        private static void Postfix(TMP_Text __instance, string sourceText)
        {
            string mm = Translator.MainMenuLabel(sourceText);
            if (mm != null && Translator.IsMainMenuPublic(__instance.transform))
            {
                if (mm != __instance.text)
                {
                    Translator.SetBusy(true);
                    try { __instance.text = mm; }
                    finally { Translator.SetBusy(false); }
                }
                return;
            }
            bool changed = false;
            Translator.Apply(ref changed, sourceText, delegate(string v) { __instance.text = v; }, __instance);
        }
    }

    [HarmonyPatch(typeof(UnityEngine.UI.Text), "set_text", new Type[] { typeof(string) })]
    internal static class PatchLegacyText
    {
        private static void Postfix(UnityEngine.UI.Text __instance, string value)
        {
            string mm = Translator.MainMenuLabel(value);
            if (mm != null && Translator.IsMainMenuPublic(__instance.transform))
            {
                if (mm != __instance.text)
                {
                    Translator.SetBusy(true);
                    try { __instance.text = mm; }
                    finally { Translator.SetBusy(false); }
                }
                return;
            }
            bool changed = false;
            Translator.Apply(ref changed, value, delegate(string v) { __instance.text = v; });
        }
    }

    // Translate IMGUI hints (tooltips drawn with GUI.Label in the mission).
    [HarmonyPatch(typeof(UnityEngine.GUI), "Label", new Type[] { typeof(Rect), typeof(string), typeof(GUIStyle) })]
    internal static class PatchGuiLabel
    {
        private static bool Prefix(Rect position, ref string text, GUIStyle style)
        {
            if (string.IsNullOrEmpty(text) || !Ru.Enabled) return true;
            string ru = Ru.Translate(text);
            if (ru == text) return true;
            UnityEngine.GUI.Label(position, ru, style);
            return false;
        }
    }

    // Keep mission faction/time toggles working after their labels are translated.
    [HarmonyPatch(typeof(MissionBriefMenu), "ParseFactionByToggle")]
    internal static class PatchParseFactionByToggle
    {
        private static bool Prefix(Toggle toggle, ref Faction __result)
        {
            string t = toggle.GetComponentInChildren<TextMeshProUGUI>().text.ToLowerInvariant();
            if (t.Contains("син") || t.Contains("blue")) { __result = Faction.Blue; return false; }
            if (t.Contains("крас") || t.Contains("red")) { __result = Faction.Red; return false; }
            if (t.Contains("нейтр") || t.Contains("neutral") || t.Contains("мирн")) { __result = Faction.Neutral; return false; }
            return true;
        }
    }

    [HarmonyPatch(typeof(MissionBriefMenu), "ParseTimeByToggle")]
    internal static class PatchParseTimeByToggle
    {
        private static bool Prefix(Toggle toggle, ref bool __result)
        {
            string t = toggle.GetComponentInChildren<TextMeshProUGUI>().text.ToLowerInvariant();
            if (t.Contains("день") || t.Contains("day")) { __result = true; return false; }
            if (t.Contains("ночь") || t.Contains("night")) { __result = false; return false; }
            return true;
        }
    }
}
