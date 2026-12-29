using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using MelonLoader;

namespace GHPC_Russian
{
    /// <summary>
    /// Public switch for the Russian localization.
    /// Other mods (for example the Mods Menu) call SetEnabled and read Enabled.
    /// </summary>
    public static class Ru
    {
        private static bool _enabled = true;
        private static bool _loaded;

        internal static Dictionary<string, string> EnToRu = new Dictionary<string, string>(StringComparer.Ordinal);
        internal static Dictionary<string, string> RuToEn = new Dictionary<string, string>(StringComparer.Ordinal);

        // cache of finished translations to keep per-frame HUD updates cheap
        private static readonly Dictionary<string, string> Cache = new Dictionary<string, string>(StringComparer.Ordinal);
        private const int CACHE_LIMIT = 8000;
        private static int _cacheAdded;

        private static readonly System.Text.RegularExpressions.Regex ReAmmoTail = new System.Text.RegularExpressions.Regex(@"^(.*?)( \(\d+ \+ \d+\))$", System.Text.RegularExpressions.RegexOptions.Compiled);
        private static readonly System.Text.RegularExpressions.Regex ReCrewPart = new System.Text.RegularExpressions.Regex(@"^(gunner|driver|commander|loader|cav ?scout|crew chief|copilot|pilot|soldier)'s (.+)$", System.Text.RegularExpressions.RegexOptions.Compiled | System.Text.RegularExpressions.RegexOptions.IgnoreCase);
        private static readonly System.Text.RegularExpressions.Regex ReUnitPlatoon = new System.Text.RegularExpressions.Regex(@"^Unit (.+) Platoon (.+)$", System.Text.RegularExpressions.RegexOptions.Compiled);
        private static readonly System.Text.RegularExpressions.Regex ReCompanyPlatoon = new System.Text.RegularExpressions.Regex(@"^Company (.+) Platoon (.+)$", System.Text.RegularExpressions.RegexOptions.Compiled);
        private static readonly System.Text.RegularExpressions.Regex ReEvent = new System.Text.RegularExpressions.Regex(@"^(Penetrated|Hit|Entered|Stopped by|Ricocheted off of|Damaged|Struck|Destroyed|Defeated) (.+)$", System.Text.RegularExpressions.RegexOptions.Compiled);
        private static readonly System.Text.RegularExpressions.Regex ReWeaponDamage = new System.Text.RegularExpressions.Regex(@"^(.+) (loader damaged|barrel compromised|breech broken|guidance unit damaged)$", System.Text.RegularExpressions.RegexOptions.Compiled);
        private static readonly System.Text.RegularExpressions.Regex ReDisabled = new System.Text.RegularExpressions.Regex(@"^(.+) disabled$", System.Text.RegularExpressions.RegexOptions.Compiled);
        private static readonly System.Text.RegularExpressions.Regex ReCrewHealth = new System.Text.RegularExpressions.Regex(@"^(.+) (killed|wounded|heavily wounded|in critical condition|not injured)$", System.Text.RegularExpressions.RegexOptions.Compiled);
        private static readonly System.Text.RegularExpressions.Regex ReWinner = new System.Text.RegularExpressions.Regex(@"^Winner: (.+)$", System.Text.RegularExpressions.RegexOptions.Compiled);
        private static readonly System.Text.RegularExpressions.Regex ReCompleted = new System.Text.RegularExpressions.Regex(@"^Completed in (\d+)h:(\d+)m:(\d+)s$", System.Text.RegularExpressions.RegexOptions.Compiled);
        private static readonly System.Text.RegularExpressions.Regex ReShot = new System.Text.RegularExpressions.Regex(@"^Shot (\d+) of (\d+)$", System.Text.RegularExpressions.RegexOptions.Compiled);
        private static readonly System.Text.RegularExpressions.Regex ReShooter = new System.Text.RegularExpressions.Regex(@"^Shooter: (.+)$", System.Text.RegularExpressions.RegexOptions.Compiled);
        private static readonly System.Text.RegularExpressions.Regex ReTarget = new System.Text.RegularExpressions.Regex(@"^Target: (.+)$", System.Text.RegularExpressions.RegexOptions.Compiled);
        private static readonly System.Text.RegularExpressions.Regex ReDistance = new System.Text.RegularExpressions.Regex(@"^Distance: ([0-9.,]+) m$", System.Text.RegularExpressions.RegexOptions.Compiled);
        private static readonly System.Text.RegularExpressions.Regex ReAmmoCount = new System.Text.RegularExpressions.Regex(@"^Ammo: (.+?) \((\d+) remaining\)$", System.Text.RegularExpressions.RegexOptions.Compiled);
        private static readonly System.Text.RegularExpressions.Regex ReAmmo = new System.Text.RegularExpressions.Regex(@"^Ammo: (.+)$", System.Text.RegularExpressions.RegexOptions.Compiled);
        private static readonly System.Text.RegularExpressions.Regex ReNextCount = new System.Text.RegularExpressions.Regex(@"^Next: (.+?) \((\d+) remaining\)$", System.Text.RegularExpressions.RegexOptions.Compiled);
        private static readonly System.Text.RegularExpressions.Regex ReNext = new System.Text.RegularExpressions.Regex(@"^Next: (.+)$", System.Text.RegularExpressions.RegexOptions.Compiled);
        private static readonly System.Text.RegularExpressions.Regex ReTimeMs = new System.Text.RegularExpressions.Regex(@"^Time: (\d+)h:(\d+)m:(\d+)s:(\d+)ms$", System.Text.RegularExpressions.RegexOptions.Compiled);
        private static readonly System.Text.RegularExpressions.Regex ReTime = new System.Text.RegularExpressions.Regex(@"^Time: (.+)$", System.Text.RegularExpressions.RegexOptions.Compiled);
        private static readonly System.Text.RegularExpressions.Regex ReMissileReady = new System.Text.RegularExpressions.Regex(@"^MISSILE READY \[(.+) \((\d+)\)\]$", System.Text.RegularExpressions.RegexOptions.Compiled);
        private static readonly System.Text.RegularExpressions.Regex ReMissileReload = new System.Text.RegularExpressions.Regex(@"^Missile Reloading: (.+)$", System.Text.RegularExpressions.RegexOptions.Compiled);
        private static readonly System.Text.RegularExpressions.Regex ReHoldFire = new System.Text.RegularExpressions.Regex(@"^Hold to fire: (.+)s$", System.Text.RegularExpressions.RegexOptions.Compiled);
        private static readonly System.Text.RegularExpressions.Regex ReMoving = new System.Text.RegularExpressions.Regex(@"^Moving (.+) from (.+) to (.+) \((\d+) seconds\)$", System.Text.RegularExpressions.RegexOptions.Compiled);
        private static readonly System.Text.RegularExpressions.Regex ReCountName = new System.Text.RegularExpressions.Regex(@"^(\d+) (.+)$", System.Text.RegularExpressions.RegexOptions.Compiled);
        private static readonly System.Text.RegularExpressions.Regex ReRemaining = new System.Text.RegularExpressions.Regex(@"^Remaining: (.+)$", System.Text.RegularExpressions.RegexOptions.Compiled);
        private static readonly System.Text.RegularExpressions.Regex ReAvailable = new System.Text.RegularExpressions.Regex(@"^Available: (.+)$", System.Text.RegularExpressions.RegexOptions.Compiled);
        private static readonly System.Text.RegularExpressions.Regex ReMeters = new System.Text.RegularExpressions.Regex(@"^(\d+(?:[.,]\d+)?) meters$", System.Text.RegularExpressions.RegexOptions.Compiled);
        private static readonly System.Text.RegularExpressions.Regex ReColorSpan = new System.Text.RegularExpressions.Regex(@"(<color=#[0-9A-Fa-f]+>)(.*?)(</color>)", System.Text.RegularExpressions.RegexOptions.Compiled);
        private static readonly System.Text.RegularExpressions.Regex ReSlowVehicle = new System.Text.RegularExpressions.Regex(@"^Slow vehicle below (\d+) km/h to fire$", System.Text.RegularExpressions.RegexOptions.Compiled);
        private static readonly System.Text.RegularExpressions.Regex ReSpeedGear = new System.Text.RegularExpressions.Regex(@"^(-?\d+(?:[.,]\d+)?) km/h - Gear (-?\d+)$", System.Text.RegularExpressions.RegexOptions.Compiled);
        private static readonly System.Text.RegularExpressions.Regex ReCountX = new System.Text.RegularExpressions.Regex(@"(?<![\d.(])(\d+)x\b", System.Text.RegularExpressions.RegexOptions.Compiled);
        private static readonly System.Text.RegularExpressions.Regex ReTimeScale = new System.Text.RegularExpressions.Regex(@"^Time Scale\s*:\s*\(?([0-9]+(?:[.,][0-9]+)?)x?\)?$", System.Text.RegularExpressions.RegexOptions.Compiled);
        private static readonly System.Text.RegularExpressions.Regex ReGunCaliber = new System.Text.RegularExpressions.Regex(@"^(\d+(?:[.,]\d+)?)mm Gun (.+)$", System.Text.RegularExpressions.RegexOptions.Compiled | System.Text.RegularExpressions.RegexOptions.IgnoreCase);
        private static readonly System.Text.RegularExpressions.Regex ReAmmoLabel = new System.Text.RegularExpressions.Regex(@"^(?:(\w+) )?(\d+(?:[.,]\d+)?)mm (AP Round|HEAT Round|HE Round|ATGM|Round)$", System.Text.RegularExpressions.RegexOptions.Compiled);
        private static readonly System.Text.RegularExpressions.Regex ReDamagedPct = new System.Text.RegularExpressions.Regex(@"^(.+) damaged(?: \((\d+)%\))?$", System.Text.RegularExpressions.RegexOptions.Compiled | System.Text.RegularExpressions.RegexOptions.IgnoreCase);
        private static readonly System.Text.RegularExpressions.Regex RePressHint = new System.Text.RegularExpressions.Regex(@"^Press \[([^\]]+)\] (?:to|for) (.+?)(\s*)$", System.Text.RegularExpressions.RegexOptions.Compiled);

        private static string ConfigPath
        {
            get
            {
                string root;
                try { root = Path.GetDirectoryName(typeof(Ru).Assembly.Location); }
                catch { root = null; }
                if (string.IsNullOrEmpty(root)) root = Directory.GetCurrentDirectory();
                return Path.Combine(root, "GHPC_Russian.cfg");
            }
        }

        public static bool Enabled
        {
            get { return _enabled; }
        }

        internal static void Init()
        {
            if (_loaded) return;
            _loaded = true;
            LoadDictionary();
            LoadCache();
            LoadSetting();
        }

        private static string CachePath
        {
            get
            {
                string root;
                try { root = Path.GetDirectoryName(typeof(Ru).Assembly.Location); }
                catch { root = null; }
                if (string.IsNullOrEmpty(root)) root = Directory.GetCurrentDirectory();
                return Path.Combine(root, "GHPC_Russian.cache");
            }
        }

        // Cache version includes a hash of the dictionary, so edits to values
        // and not only new keys drop the old cache.
        private static string CacheVersion()
        {
            ulong h = 1469598103934665603UL;
            foreach (KeyValuePair<string, string> kv in EnToRu)
            {
                string s = kv.Key + "\u0001" + kv.Value;
                for (int i = 0; i < s.Length; i++) { h ^= s[i]; h *= 1099511628211UL; }
                h ^= 2; h *= 1099511628211UL;
            }
            return "#v=" + EnToRu.Count + "-" + h.ToString("x16");
        }

        private static void LoadCache()
        {
            try
            {
                string path = CachePath;
                if (!File.Exists(path)) return;
                string[] lines = File.ReadAllLines(path, Encoding.UTF8);
                if (lines.Length == 0) return;
                if (lines[0] != CacheVersion()) return;
                for (int i = 1; i < lines.Length; i++)
                {
                    string line = lines[i];
                    int sep = line.IndexOf('\t');
                    if (sep <= 0) continue;
                    try
                    {
                        string k = Encoding.UTF8.GetString(Convert.FromBase64String(line.Substring(0, sep)));
                        string v = Encoding.UTF8.GetString(Convert.FromBase64String(line.Substring(sep + 1)));
                        if (!string.IsNullOrEmpty(k)) Cache[k] = v;
                    }
                    catch { }
                }
                MelonLogger.Msg("[GHPC_Russian] кэш загружен: " + Cache.Count);
            }
            catch (Exception e)
            {
                MelonLogger.Warning("[GHPC_Russian] cache read failed: " + e.Message);
            }
        }

        private static void SaveCache()
        {
            try
            {
                StringBuilder sb = new StringBuilder();
                sb.Append(CacheVersion()).Append('\n');
                foreach (KeyValuePair<string, string> kv in Cache)
                {
                    if (kv.Value == kv.Key) continue;
                    sb.Append(Convert.ToBase64String(Encoding.UTF8.GetBytes(kv.Key)))
                      .Append('\t')
                      .Append(Convert.ToBase64String(Encoding.UTF8.GetBytes(kv.Value)))
                      .Append('\n');
                }
                File.WriteAllText(CachePath, sb.ToString(), new UTF8Encoding(false));
            }
            catch (Exception e)
            {
                MelonLogger.Warning("[GHPC_Russian] cache write failed: " + e.Message);
            }
        }

        public static void SetEnabled(bool value)
        {
            if (_enabled == value)
            {
                Translator.Sweep();
                return;
            }
            _enabled = value;
            SaveSetting();
            Translator.Sweep();
            MelonLogger.Msg("[GHPC_Russian] " + (value ? "Русский язык включён" : "Русский язык выключен"));
        }

        public static void Toggle()
        {
            SetEnabled(!_enabled);
        }

        internal static string Translate(string english)
        {
            if (string.IsNullOrEmpty(english)) return english;
            string ru;
            if (english.StartsWith("<size=22>Updated")) MelonLogger.Msg("[GHPC_Russian] debug TryExact input len=" + english.Length + " contains=" + EnToRu.ContainsKey(english));
            if (TryExact(english, out ru)) return ru;
            string cached;
            if (Cache.TryGetValue(english, out cached)) return cached;
            string result = TranslateUncached(english);
            if (Cache.Count >= CACHE_LIMIT) Cache.Clear();
            Cache[english] = result;
            _cacheAdded++;
            if (_cacheAdded >= 200)
            {
                _cacheAdded = 0;
                SaveCache();
            }
            return result;
        }

        private static string TranslateUncached(string english)
        {
            string ru;
            if (TryExact(english, out ru)) return ru;
            // change log: the game fills in the version number at runtime
            if (english.IndexOf("Early Access Change Log", StringComparison.Ordinal) >= 0)
            {
                string fixedVer = System.Text.RegularExpressions.Regex.Replace(english, @"\(Game version: [^)]*\)", "(Game version: $$VERSION$$)");
                if (TryExact(fixedVer, out ru)) return ru;
            }
            // ammo with count tail: "3BM28 APFSDS-T (1 + 7)"
            System.Text.RegularExpressions.Match mc = ReAmmoTail.Match(english);
            if (mc.Success)
            {
                string baseEn = mc.Groups[1].Value;
                string tail = mc.Groups[2].Value;
                string baseRu;
                if (TryExact(baseEn, out baseRu)) return baseRu + tail;
                string baseDyn = ApplyDynamic(baseEn);
                if (baseDyn != baseEn) return baseDyn + tail;
            }
            // multi-line text: translate each line on its own
            if (english.IndexOf('\n') >= 0)
            {
                string[] lines = english.Split('\n');
                bool any = false;
                for (int i = 0; i < lines.Length; i++)
                {
                    string line = lines[i];
                    string tr;
                    if (TryExact(line, out tr)) { lines[i] = tr; any = true; continue; }
                    int sep = line.IndexOf(" > ", StringComparison.Ordinal);
                    if (sep > 0)
                    {
                        string left = line.Substring(0, sep);
                        string ltr;
                        if (TryExact(left, out ltr)) { lines[i] = ltr + line.Substring(sep); any = true; continue; }
                    }
                    string dyn = ApplyDynamic(line);
                    if (dyn != line) { lines[i] = dyn; any = true; }
                }
                if (any) return string.Join("\n", lines);
            }
            else
            {
                string dyn = ApplyDynamic(english);
                if (dyn != english) return dyn;
            }
            return english;
        }

        private static string ApplyDynamic(string line)
        {
            if (string.IsNullOrEmpty(line)) return line;
            // ammo with count tail: "3BM28 APFSDS-T (1 + 7)"
            System.Text.RegularExpressions.Match mc = ReAmmoTail.Match(line);
            if (mc.Success)
            {
                string baseEn = mc.Groups[1].Value;
                string tail = mc.Groups[2].Value;
                string baseRu;
                if (TryExact(baseEn, out baseRu)) return baseRu + tail;
                string baseDyn = ApplyDynamic(baseEn);
                if (baseDyn != baseEn) return baseDyn + tail;
            }
            string s = line;
            s = DynamicPatterns(s);
            const string pCur = "Current streak: ";
            const string pBest = "Best streak: ";
            const string pFac = "Faction: ";
            const string pObj = "Objective: ";
            const string pAttack = "Attacking ";
            if (s.StartsWith(pAttack)) s = "Атакует " + TranslateRest(s.Substring(pAttack.Length));
            if (s.StartsWith(pCur)) s = "Текущая серия: " + s.Substring(pCur.Length);
            else if (s.StartsWith(pBest)) s = "Лучшая серия: " + s.Substring(pBest.Length);
            else if (s.StartsWith(pFac))
            {
                string val = s.Substring(pFac.Length);
                string valRu;
                if (TryExact(val, out valRu)) s = "Сторона: " + valRu;
                else { string vd = ApplyDynamic(val); s = "Сторона: " + (vd != val ? vd : val); }
            }
            else if (s.StartsWith(pObj))
            {
                string val = s.Substring(pObj.Length);
                string valRu;
                if (TryExact(val, out valRu)) s = "Цель: " + valRu;
                else { string vd = ApplyDynamic(val); s = "Цель: " + (vd != val ? vd : val); }
            }
            // country tags in unit names: "M1IP (USA)", "T-72M1 (USSR)"
            if (s.IndexOf('(') >= 0)
            {
                s = s.Replace(" (USA)", " (США)").Replace(" (USSR)", " (СССР)")
                     .Replace(" (FRG)", " (ФРГ)").Replace(" (GDR)", " (ГДР)");
            }
            // mission config labels: "Friendly Tank", "Enemy 105mm AP Round"
            if (s.StartsWith("Friendly ") || s.StartsWith("Enemy "))
            {
                string side = s.StartsWith("Friendly ") ? "Свои: " : "Противник: ";
                string rest = s.Substring(s.IndexOf(' ') + 1);
                string restRu;
                if (TryExact(rest, out restRu))
                {
                    s = side + restRu;
                }
                else
                {
                    System.Text.RegularExpressions.Match ma = System.Text.RegularExpressions.Regex.Match(rest, @"^(\d+)mm (AP Round|HEAT Round|HE Round|ATGM|Round)$");
                    if (ma.Success)
                    {
                        string kind;
                        switch (ma.Groups[2].Value)
                        {
                            case "AP Round": kind = "БПС"; break;
                            case "HEAT Round": kind = "КС"; break;
                            case "HE Round": kind = "ОФС"; break;
                            case "ATGM": kind = "ПТУР"; break;
                            default: kind = "Снаряд"; break;
                        }
                        s = side + ma.Groups[1].Value + " мм " + kind;
                    }
                }
            }
            // vehicle class labels in dynamic briefings
            if (s.StartsWith("Tank - ")) s = "Танк - " + TranslateRest(s.Substring(7));
            else if (s.StartsWith("IFV - ")) s = "БМП - " + TranslateRest(s.Substring(6));
            else if (s.StartsWith("APC - ")) s = "БТР - " + TranslateRest(s.Substring(6));
            else             if (s.StartsWith("Scout - ")) s = "Разведчик - " + TranslateRest(s.Substring(8));
            else if (s.StartsWith("Anti Tank Emplacement - ")) s = "Противотанковое орудие - " + TranslateRest(s.Substring(23));
            // Soviet vehicle names
            s = s.Replace("T-72M1", "Т-72М1").Replace("T-72M", "Т-72М").Replace("T-72", "Т-72");
            s = s.Replace("T-80B", "Т-80Б").Replace("T-64B", "Т-64Б").Replace("T-64R", "Т-64Р").Replace("T-64A", "Т-64А").Replace("T-64", "Т-64").Replace("T-55A", "Т-55А");
            s = s.Replace("BMP-1P", "БМП-1П").Replace("BMP-1", "БМП-1").Replace("BMP-2", "БМП-2");
            s = s.Replace("BTR-60PB", "БТР-60ПБ").Replace("BTR-70", "БТР-70");
            s = s.Replace("BRDM-2", "БРДМ-2");
            s = s.Replace("URAL375D", "УРАЛ-375Д");
            s = s.Replace("Ural 375D", "УРАЛ-375Д").Replace("Ural-375D", "УРАЛ-375Д");
            s = s.Replace("Урал-375Д", "УРАЛ-375Д");
            s = s.Replace("UAZ-469", "УАЗ-469");
            s = s.Replace("KPz T-72M1", "Т-72М1").Replace("KPz T-72M", "Т-72М").Replace("KPz T-72", "Т-72");
            s = s.Replace("M2 Bradley", "М2 Брэдли").Replace("M2BRADLEY", "М2 Брэдли").Replace("Bradley", "Брэдли");
            s = s.Replace("Marder", "Мардер").Replace("Leopard", "Леопард").Replace("Abrams", "Абрамс");
            s = s.Replace("East German National People's Army", "ННА ГДР").Replace("German National People's Army", "ННА ГДР");
            s = s.Replace("9K111", "9К111").Replace("Anti Tank Emplacement", "Противотанковое орудие");
            s = s.Replace("PT-76B", "ПТ-76Б").Replace("SPW-60PB", "БТР-60ПБ").Replace("Luchs A2", "Лукс А2");
            try { s = System.Text.RegularExpressions.Regex.Replace(s, @"obr\.\s*", "обр. "); } catch { }
            s = s.Replace("- MZ", "- МЗ");
            s = s.Replace(" platoons", " взводов").Replace(" platoon", " взвод");
            try { s = ReCountX.Replace(s, "$1×"); } catch { }
            s = s.Replace(" (Passive)", " (пассив.)").Replace(" (PASSIVE)", " (пассив.)").Replace("(Passive)", "(пассив.)").Replace("(PASSIVE)", "(пассив.)");
            // smoke salvo menu labels: "Fire Salvo 1".."N"
            if (s.StartsWith("Fire Salvo ")) s = "Залп " + s.Substring("Fire Salvo ".Length);
            // speed and gear HUD: "0.0 km/h - Gear 0"
            System.Text.RegularExpressions.Match ms = ReSlowVehicle.Match(s);
            if (ms.Success) s = "Снизьте скорость ниже " + ms.Groups[1].Value + " км/ч, чтобы стрелять";
            else if (s.IndexOf(" km/h", StringComparison.Ordinal) >= 0)
            {
                System.Text.RegularExpressions.Match mg = ReSpeedGear.Match(s);
                if (mg.Success) s = mg.Groups[1].Value + " км/ч - Передача " + mg.Groups[2].Value;
                else s = s.Replace(" km/h", " км/ч");
            }
            // key hints with mouse buttons: "[LMB] Fire", "[RMB or Q] ..."
            if (s.IndexOf("LMB", StringComparison.Ordinal) >= 0 || s.IndexOf("RMB", StringComparison.Ordinal) >= 0 || s.IndexOf("MOUSEWHEEL", StringComparison.Ordinal) >= 0)
            {
                s = s.Replace("LMB", "Левая кнопка мыши").Replace("RMB", "Правая кнопка мыши").Replace("MOUSEWHEEL", "Колесо мыши");
            }
            // full mouse button names in camera help and controls list
            if (s.IndexOf("Mouse", StringComparison.Ordinal) >= 0)
            {
                s = s.Replace("Left Mouse Button", "Левая кнопка мыши").Replace("Right Mouse Button", "Правая кнопка мыши")
                     .Replace("Middle Mouse Button", "Средняя кнопка мыши").Replace("Mouse Wheel", "Колесо мыши");
            }
            // player marker in AAR and unit menu
            s = s.Replace(" (PLAYER)", " (ИГРОК)").Replace(" (LEADER)", " (ВЕДУЩИЙ)")
                 .Replace(" (PLATOON LEADER)", " (КОМАНДИР ВЗВОДА)").Replace(" (IN PLATOON)", " (В СОСТАВЕ ВЗВОДА)");
            return s;
        }

        private static string DynamicPatterns(string s)
        {
            System.Text.RegularExpressions.Match m;
            // objectives list: "- Seize Objective Alpha"
            if (s.StartsWith("- "))
            {
                string rest0 = s.Substring(2);
                string tr0 = TranslateRest(rest0);
                if (tr0 != rest0) return "- " + tr0;
                return s;
            }
            // radio spotting messages with TMPro color tags
            if (s.IndexOf("<color=#", StringComparison.Ordinal) >= 0)
            {
                try
                {
                    s = ReColorSpan.Replace(s, delegate(System.Text.RegularExpressions.Match cm)
                    {
                        string inner = cm.Groups[2].Value;
                        string tr = TranslateInner(inner);
                        return cm.Groups[1].Value + tr + cm.Groups[3].Value;
                    });
                }
                catch { }
                if (s.IndexOf(" Spotted ", StringComparison.Ordinal) >= 0) s = s.Replace(" Spotted ", " Замечено: ");
                s = s.Replace(", NorthEast", ", северо-восток").Replace(", NorthWest", ", северо-запад").Replace(", SouthEast", ", юго-восток").Replace(", SouthWest", ", юго-запад")
                     .Replace(", North", ", север").Replace(", South", ", юг").Replace(", East", ", восток").Replace(", West", ", запад");
                return s;
            }
            // crew body part names: "gunner's left arm"
            m = ReCrewPart.Match(s);
            if (m.Success)
            {
                string role = m.Groups[1].Value.ToLowerInvariant();
                string gen;
                switch (role)
                {
                    case "gunner": gen = "наводчика"; break;
                    case "driver": gen = "механика-водителя"; break;
                    case "commander": gen = "командира"; break;
                    case "loader": gen = "заряжающего"; break;
                    case "cavscout": case "cav scout": gen = "разведчика"; break;
                    case "crew chief": gen = "борттехника"; break;
                    case "copilot": gen = "второго пилота"; break;
                    case "pilot": gen = "пилота"; break;
                    default: gen = "солдата"; break;
                }
                string part = m.Groups[2].Value;
                string blastSuffix = "";
                if (part.EndsWith(" with blast", StringComparison.Ordinal))
                {
                    part = part.Substring(0, part.Length - " with blast".Length);
                    blastSuffix = " (взрывом)";
                }
                string partRu = TranslateRest(part);
                if (partRu.Length > 0 && char.IsUpper(partRu[0]) && part == part.ToLowerInvariant()) partRu = char.ToLowerInvariant(partRu[0]) + partRu.Substring(1);
                return partRu + " " + gen + blastSuffix;
            }
            // platoon display names in unit menu
            m = ReUnitPlatoon.Match(s);
            if (m.Success) return "Взвод " + m.Groups[2].Value + ", часть " + m.Groups[1].Value;
            m = ReCompanyPlatoon.Match(s);
            if (m.Success) return "Взвод " + m.Groups[2].Value + ", рота " + m.Groups[1].Value;
            // time scale HUD: "Time Scale: (0.125x)", "Time Scale : 0.5"
            m = ReTimeScale.Match(s);
            if (m.Success) return "Скорость времени: (" + m.Groups[1].Value.Replace('.', ',') + "×)";
            // gun names: "105mm Gun L7A3 L/52"
            m = ReGunCaliber.Match(s);
            if (m.Success) return m.Groups[1].Value.Replace('.', ',') + "-мм пушка " + TranslateRest(m.Groups[2].Value);
            // mission config ammo labels: "105mm AP Round", "Enemy 125mm HEAT Round"
            m = ReAmmoLabel.Match(s);
            if (m.Success)
            {
                string kind;
                switch (m.Groups[3].Value)
                {
                    case "AP Round": kind = "БПС"; break;
                    case "HEAT Round": kind = "КС"; break;
                    case "HE Round": kind = "ОФС"; break;
                    case "ATGM": kind = "ПТУР"; break;
                    default: kind = "снаряд"; break;
                }
                string side = "";
                if (m.Groups[1].Success)
                {
                    string w = m.Groups[1].Value;
                    if (w == "Friendly") side = "Свои: ";
                    else if (w == "Enemy") side = "Противник: ";
                    else if (w == "Blue" || w == "Blufor" || w == "BLUFOR") side = "Синие: ";
                    else if (w == "Red" || w == "Redfor" || w == "REDFOR") side = "Красные: ";
                    else if (w == "Neutral") side = "Нейтральные: ";
                    else side = TranslateRest(w) + " ";
                }
                return side + m.Groups[2].Value.Replace('.', ',') + "-мм " + kind;
            }
            // vehicle part damage with percentage: "Engine damaged (56%)"
            m = ReDamagedPct.Match(s);
            if (m.Success)
            {
                string what = m.Groups[1].Value;
                string whatRu = TranslateRest(what);
                if (whatRu != what)
                {
                    string dmg;
                    if (whatRu.EndsWith("а") || whatRu.EndsWith("я")) dmg = "повреждена";
                    else if (whatRu.EndsWith("о") || whatRu.EndsWith("е")) dmg = "повреждено";
                    else dmg = "повреждён";
                    return whatRu + " " + dmg + (m.Groups[2].Success ? " (" + m.Groups[2].Value + "%)" : "");
                }
            }
            // key hints: "Press [Enter] to show mission results" (keep key name)
            m = RePressHint.Match(s);
            if (m.Success)
            {
                string tail = m.Groups[2].Value;
                string tailRu = null;
                if (tail == "show mission results") tailRu = "показать результаты миссии";
                else if (tail == "hide mission results") tailRu = "скрыть результаты миссии";
                else if (tail == "close") tailRu = "закрыть";
                else if (tail == "view AAR") tailRu = "открыть разбор боя";
                else if (tail == "after-action review") tailRu = "открыть разбор боя";
                else if (tail == "menu") tailRu = "открыть меню";
                else if (tail == "continue") tailRu = "продолжить";
                else { string tr = TranslateRest(tail); if (tr != tail) tailRu = tr; }
                if (tailRu != null) return "Нажмите [" + m.Groups[1].Value + "], чтобы " + tailRu + m.Groups[3].Value;
            }
            // event text and mission name on one line: "Your force has been destroyed. Fall back! Raid Kingfisher"
            if (s.IndexOf(" Raid ", StringComparison.Ordinal) > 0)
            {
                int ridx = s.LastIndexOf(" Raid ", StringComparison.Ordinal);
                string rtitle = s.Substring(ridx + 1);
                string rtitleRu;
                if (TryExact(rtitle, out rtitleRu))
                {
                    string rhead = s.Substring(0, ridx);
                    string rheadRu;
                    if (!TryExact(rhead, out rheadRu)) rheadRu = ApplyDynamic(rhead);
                    if (rheadRu != rhead) return rheadRu + " " + rtitleRu;
                }
            }
            // penetration log and similar event lines
            m = ReEvent.Match(s);
            if (m.Success)
            {
                string pre;
                switch (m.Groups[1].Value)
                {
                    case "Penetrated": pre = "Пробито: "; break;
                    case "Hit": pre = "Попадание: "; break;
                    case "Entered": pre = "Вошло: "; break;
                    case "Stopped by": pre = "Остановлено: "; break;
                    case "Ricocheted off of": pre = "Рикошет от: "; break;
                    case "Damaged": pre = "Повреждено: "; break;
                    case "Struck": pre = "Удар: "; break;
                    case "Destroyed": pre = "Уничтожено: "; break;
                    default: pre = "Преодолено: "; break;
                }
                return pre + TranslateRest(m.Groups[2].Value);
            }
            // weapon damage: "Main gun loader damaged", "Autocannon barrel compromised"
            m = ReWeaponDamage.Match(s);
            if (m.Success)
            {
                string w = TranslateRest(m.Groups[1].Value);
                string tail = m.Groups[2].Value;
                if (tail == "loader damaged") tail = "заряжающий выведен из строя";
                else if (tail == "barrel compromised") tail = "ствол повреждён";
                else if (tail == "breech broken") tail = "затвор сломан";
                else tail = "блок наведения повреждён";
                return w + " " + tail;
            }
            // aiming platform damage: "Turret drive disabled"
            m = ReDisabled.Match(s);
            if (m.Success)
            {
                string what = m.Groups[1].Value;
                string whatRu = TranslateRest(what);
                if (whatRu != what) return whatRu + " — отказ";
            }
            // crew health lines: "Gunner killed", "Loader heavily wounded"
            m = ReCrewHealth.Match(s);
            if (m.Success)
            {
                string who = m.Groups[1].Value;
                string whoRu = TranslateRest(who);
                if (whoRu != who)
                {
                    string st = m.Groups[2].Value;
                    string stRu;
                    if (!TryExact(st, out stRu)) stRu = st;
                    return whoRu + " " + stRu;
                }
            }
            // mission results
            m = ReWinner.Match(s);
            if (m.Success)
            {
                string win = m.Groups[1].Value;
                if (win == "none") return "Победитель: ничья";
                return "Победитель: " + TranslateRest(win);
            }
            m = ReCompleted.Match(s);
            if (m.Success) return "Завершено за " + m.Groups[1].Value + " ч " + m.Groups[2].Value + " мин " + m.Groups[3].Value + " с";
            // AAR panel
            m = ReShot.Match(s);
            if (m.Success) return "Выстрел " + m.Groups[1].Value + " из " + m.Groups[2].Value;
            m = ReShooter.Match(s);
            if (m.Success) return "Стрелявший: " + TranslateRest(m.Groups[1].Value.Replace(" (PLAYER)", " (ИГРОК)"));
            m = ReTarget.Match(s);
            if (m.Success) return "Цель: " + TranslateRest(m.Groups[1].Value);
            m = ReDistance.Match(s);
            if (m.Success) return "Дистанция: " + m.Groups[1].Value + " м";
            m = ReAmmoCount.Match(s);
            if (m.Success) return "Снаряд: " + TranslateRest(m.Groups[1].Value) + " (осталось " + m.Groups[2].Value + ")";
            m = ReAmmo.Match(s);
            if (m.Success) return "Снаряд: " + TranslateRest(m.Groups[1].Value);
            m = ReNextCount.Match(s);
            if (m.Success) return "Следующий: " + TranslateRest(m.Groups[1].Value) + " (осталось " + m.Groups[2].Value + ")";
            m = ReNext.Match(s);
            if (m.Success) return "Следующий: " + TranslateRest(m.Groups[1].Value);
            m = ReTimeMs.Match(s);
            if (m.Success) return "Время: " + m.Groups[1].Value + " ч " + m.Groups[2].Value + " мин " + m.Groups[3].Value + " с " + m.Groups[4].Value + " мс";
            m = ReTime.Match(s);
            if (m.Success) return "Время: " + m.Groups[1].Value;
            m = ReMissileReady.Match(s);
            if (m.Success) return "РАКЕТА ГОТОВА [" + TranslateRest(m.Groups[1].Value) + " (" + m.Groups[2].Value + ")]";
            m = ReMissileReload.Match(s);
            if (m.Success) return "Перезарядка ракеты: " + m.Groups[1].Value;
            m = ReHoldFire.Match(s);
            if (m.Success) return "Держите, чтобы выстрелить: " + m.Groups[1].Value + " с";
            // ammo loading: "Moving DM23 APFSDS-T from hull spare rack to ready rack (6 seconds)"
            m = ReMoving.Match(s);
            if (m.Success)
            {
                string ammo = m.Groups[1].Value;
                string ammoRu;
                System.Text.RegularExpressions.Match mc = ReCountName.Match(ammo);
                if (mc.Success && (TryExact(mc.Groups[2].Value, out ammoRu) || ApplyDynamic(mc.Groups[2].Value) != mc.Groups[2].Value))
                {
                    if (!TryExact(mc.Groups[2].Value, out ammoRu)) ammoRu = ApplyDynamic(mc.Groups[2].Value);
                    ammoRu = mc.Groups[1].Value + " шт. " + ammoRu;
                }
                else ammoRu = TranslateRest(ammo);
                return "Перенос: " + ammoRu + " (" + TranslateRest(m.Groups[2].Value) + " → " + TranslateRest(m.Groups[3].Value) + ", " + m.Groups[4].Value + " с)";
            }
            m = ReRemaining.Match(s);
            if (m.Success) return "Осталось: " + m.Groups[1].Value;
            m = ReAvailable.Match(s);
            if (m.Success) return "Доступно: " + m.Groups[1].Value;
            m = ReMeters.Match(s);
            if (m.Success) return m.Groups[1].Value + " метров";
            string unitRu = TranslateUnitName(s);
            if (unitRu != s) return unitRu;
            return s;
        }

        private static string UnitTypeRu(string key, out string gender)
        {
            switch (key)
            {
                case "platoon": case "pltn": case "plt": gender = "m"; return "взвод";
                case "co": case "coy": gender = "f"; return "рота";
                case "sqd": gender = "n"; return "отделение";
                case "tank unit": gender = "m"; return "танковый взвод";
                case "ifv unit": gender = "m"; return "взвод БМП";
                case "apc unit": gender = "m"; return "взвод БТР";
                case "qrf tank plt": case "qrf tank platoon": gender = "m"; return "танковый взвод СБР";
                case "us qrf unit": gender = "m"; return "отряд СБР США";
                case "qrf unit": gender = "m"; return "отряд СБР";
                case "ai tank security platoon": gender = "m"; return "танковый взвод охраны";
                case "leo tank section": gender = "n"; return "танковое отделение «Леопард»";
                case "leo platoon": case "leo plt": gender = "m"; return "взвод «Леопард»";
                case "platoon hq": gender = "m"; return "штаб взвода";
                case "squad": gender = "n"; return "отделение";
                case "section": case "sec": case "sect": gender = "n"; return "отделение";
                case "section apc": gender = "n"; return "отделение БТР";
                case "mech section": gender = "n"; return "мотострелковое отделение";
                case "scout section": gender = "n"; return "разведывательное отделение";
                case "tank section": gender = "n"; return "танковое отделение";
                case "tank platoon": gender = "m"; return "танковый взвод";
                case "anti tank squad": gender = "n"; return "противотанковое отделение";
                case "anti-tank squad": gender = "n"; return "противотанковое отделение";
                case "screen section": gender = "n"; return "отделение заслона";
                case "rifle squad": gender = "n"; return "стрелковое отделение";
                case "recon platoon": case "recon pltn": gender = "m"; return "разведывательный взвод";
                case "truck platoon": gender = "m"; return "взвод грузовиков";
                case "ifv platoon": gender = "m"; return "взвод БМП";
                case "apc platoon": gender = "m"; return "взвод БТР";
                case "arty platoon": gender = "m"; return "взвод артиллерии";
                case "artillery battery": gender = "f"; return "артиллерийская батарея";
                case "company": gender = "f"; return "рота";
                case "battalion": gender = "m"; return "батальон";
                case "command post": gender = "m"; return "командный пункт";
                case "atgm team": gender = "m"; return "противотанковый расчёт";
                case "anti tank team": gender = "m"; return "противотанковый расчёт";
                case "assets": gender = "n"; return "силы";
            }
            gender = null;
            return null;
        }

        private static string OrdinalRu(int n, string gender)
        {
            string end;
            if (gender == "f") end = "-я";
            else if (gender == "n") end = "-е";
            else end = "-й";
            return n + end;
        }

        private static string CallSignRu(string name)
        {
            switch (name.ToLowerInvariant())
            {
                case "alpha": return "Альфа";
                case "bravo": return "Браво";
                case "charlie": return "Чарли";
                case "delta": return "Дельта";
                case "echo": return "Эхо";
                case "foxtrot": return "Фокстрот";
                case "golf": return "Гольф";
                case "hotel": return "Отель";
                case "india": return "Индия";
                case "kilo": return "Кило";
            }
            return null;
        }

        private static string TranslateUnitPart(string p)
        {
            string t = p.Trim();
            if (t.Length == 0) return p;
            string low = t.ToLowerInvariant();
            if (low == "co hq") return "Штаб";
            if (low == "command") return "Командование";
            if (low == "hq") return "Штаб";
            string g;
            string mapped = UnitTypeRu(low, out g);
            if (mapped != null) return mapped;
            System.Text.RegularExpressions.Match m;
            // "1st Co 1st Plt", "2nd Co 2nd Pltn", "3rd Co 2nd Plt A Sec"
            m = System.Text.RegularExpressions.Regex.Match(t, @"^(\d+)(?:st|nd|rd|th)?\s+(?:Co|Company)\s+(.+)$", System.Text.RegularExpressions.RegexOptions.IgnoreCase);
            if (m.Success)
            {
                string sub = m.Groups[2].Value.Trim();
                string subRu = TranslateUnitPart(sub);
                if (subRu != sub) return OrdinalRu(int.Parse(m.Groups[1].Value), "f") + " рота, " + subRu;
            }
            // "A Co 1st Plt", "B Co 2nd Plt"
            m = System.Text.RegularExpressions.Regex.Match(t, @"^([A-Za-z])\s+(?:Co|Company)\s+(.+)$", System.Text.RegularExpressions.RegexOptions.IgnoreCase);
            if (m.Success)
            {
                string sub = m.Groups[2].Value.Trim();
                string subRu = TranslateUnitPart(sub);
                if (subRu != sub) return "Рота " + m.Groups[1].Value.ToUpperInvariant() + ", " + subRu;
            }
            // "Blu 1st Platoon", "Red 2nd Platoon", "Blufor 1st platoon"
            m = System.Text.RegularExpressions.Regex.Match(t, @"^(Blu|Blue|Blufor|BLUFOR|Red|Redfor|REDFOR)\s+(.+)$");
            if (m.Success)
            {
                string sideKey = m.Groups[1].Value.ToLowerInvariant();
                string sideRu = (sideKey == "red" || sideKey == "redfor") ? "Красные" : "Синие";
                string sub = m.Groups[2].Value.Trim();
                string subRu = TranslateUnitPart(sub);
                if (subRu != sub) return sideRu + ": " + subRu;
            }
            // "2nd Co 3rd Plt A Sec"
            m = System.Text.RegularExpressions.Regex.Match(t, @"^(\d+)(?:st|nd|rd|th)?\s+(Plt|Platoon|Pltn)\s+([A-Za-z0-9]+)\s+(Sec|Sect|Section|Squad)$", System.Text.RegularExpressions.RegexOptions.IgnoreCase);
            if (m.Success)
            {
                string plRu = UnitTypeRu("platoon", out g);
                string secRu = UnitTypeRu("section", out g);
                return OrdinalRu(int.Parse(m.Groups[1].Value), "m") + " " + plRu + ", " + secRu + " " + m.Groups[3].Value.ToUpperInvariant();
            }
            // "2nd Platoon A Section", "1st Plt A Sec"
            m = System.Text.RegularExpressions.Regex.Match(t, @"^(\d+)(?:st|nd|rd|th)?\s+(Platoon|Pltn|Plt|Squad|Section|Company)\s+([A-Za-z])\s+(Section|Sec|Sect|Squad)$", System.Text.RegularExpressions.RegexOptions.IgnoreCase);
            if (m.Success)
            {
                int n = int.Parse(m.Groups[1].Value);
                string leftRu = UnitTypeRu(m.Groups[2].Value.ToLowerInvariant(), out g);
                string leftGender = g;
                string rightRu = UnitTypeRu(m.Groups[4].Value.ToLowerInvariant(), out g);
                if (leftRu != null && rightRu != null) return OrdinalRu(n, leftGender) + " " + leftRu + ", " + rightRu + " " + m.Groups[3].Value.ToUpperInvariant();
            }
            // "4th Plt 1st Sect"
            m = System.Text.RegularExpressions.Regex.Match(t, @"^(\d+)(?:st|nd|rd|th)?\s+(Platoon|Pltn|Plt)\s+(\d+)(?:st|nd|rd|th)?\s+(Sec|Sect|Section|Squad)$", System.Text.RegularExpressions.RegexOptions.IgnoreCase);
            if (m.Success)
            {
                string plRu = UnitTypeRu("platoon", out g);
                string secRu = UnitTypeRu("section", out g);
                return OrdinalRu(int.Parse(m.Groups[1].Value), "m") + " " + plRu + ", " + secRu + " " + m.Groups[3].Value;
            }
            // "1st Platoon", "2nd Mech Section", "3rd Tank Section"
            m = System.Text.RegularExpressions.Regex.Match(t, @"^(\d+)(?:st|nd|rd|th)\s+(.+)$");
            if (m.Success)
            {
                int n = int.Parse(m.Groups[1].Value);
                string tail = m.Groups[2].Value.Trim();
                string tailLow = tail.ToLowerInvariant();
                if (tailLow == "batt hq" || tailLow == "btn hq") return "Штаб " + n + "-го батальона";
                if (tailLow.StartsWith("batt hq ") || tailLow.StartsWith("btn hq "))
                {
                    string rest = tail.Substring(8).Trim();
                    string restRu = rest.EndsWith(" A") || rest.EndsWith(" B") || rest.EndsWith(" C") ? "ПТУР " + rest.Substring(rest.Length - 1) : rest;
                    return "Штаб " + n + "-го батальона, " + restRu;
                }
                string typeRu = UnitTypeRu(tailLow, out g);
                if (typeRu != null) return OrdinalRu(n, g) + " " + typeRu;
            }
            // "Screen Section 1", "Anti Tank Squad 2"
            m = System.Text.RegularExpressions.Regex.Match(t, @"^(.+?)\s+(\d+)$");
            if (m.Success)
            {
                string typeRu = UnitTypeRu(m.Groups[1].Value.Trim().ToLowerInvariant(), out g);
                if (typeRu != null) return typeRu + " " + m.Groups[2].Value;
            }
            // "A Section", "B Section"
            m = System.Text.RegularExpressions.Regex.Match(t, @"^([A-Za-z])\s+(Section|Sec|Sect|Squad|Platoon)$", System.Text.RegularExpressions.RegexOptions.IgnoreCase);
            if (m.Success)
            {
                string typeRu = UnitTypeRu(m.Groups[2].Value.ToLowerInvariant(), out g);
                return typeRu.Substring(0, 1).ToUpperInvariant() + typeRu.Substring(1) + " " + m.Groups[1].Value.ToUpperInvariant();
            }
            // "Alpha Section"
            m = System.Text.RegularExpressions.Regex.Match(t, @"^([A-Za-z]+)\s+(Section|Squad|Platoon)$", System.Text.RegularExpressions.RegexOptions.IgnoreCase);
            if (m.Success)
            {
                string cs = CallSignRu(m.Groups[1].Value);
                if (cs != null)
                {
                    string typeRu = UnitTypeRu(m.Groups[2].Value.ToLowerInvariant(), out g);
                    return typeRu.Substring(0, 1).ToUpperInvariant() + typeRu.Substring(1) + " «" + cs + "»";
                }
            }
            return p;
        }

        private static string TranslateUnitName(string s)
        {
            if (s.Length == 0 || s.Length > 50) return s;
            bool hasKeyword = false;
            string low = s.ToLowerInvariant();
            if (System.Text.RegularExpressions.Regex.IsMatch(low, @"\b(platoon|pltn|plt|squad|sqd|section|sec|coy|unit)\b") || low == "co hq" || low == "command" || low == "assets") hasKeyword = true;
            if (!hasKeyword) return s;
            if (low.IndexOf(", ") >= 0)
            {
                string[] parts = s.Split(new string[] { ", " }, StringSplitOptions.None);
                bool any = false;
                for (int i = 0; i < parts.Length; i++)
                {
                    string r = TranslateUnitPart(parts[i]);
                    if (r != parts[i]) { parts[i] = r; any = true; }
                }
                return any ? string.Join(", ", parts) : s;
            }
            return TranslateUnitPart(s);
        }

        private static string TranslateInner(string inner)
        {
            if (string.IsNullOrEmpty(inner)) return inner;
            string ru;
            if (TryExact(inner, out ru)) return ru;
            if (inner.EndsWith(": ", StringComparison.Ordinal))
            {
                string head = inner.Substring(0, inner.Length - 2);
                if (TryExact(head, out ru)) return ru + ": ";
                string hd = ApplyDynamic(head);
                if (hd != head) return hd + ": ";
            }
            return TranslateRest(inner);
        }

        private static string TranslateRest(string rest)
        {
            string ru;
            if (TryExact(rest, out ru)) return ru;
            string dyn = ApplyDynamic(rest);
            return dyn != rest ? dyn : rest;
        }

        private static string NormalizeNewlines(string s)
        {
            if (string.IsNullOrEmpty(s)) return s;
            s = s.Replace("\r\n", "\n").Replace('\r', '\n');
            // collapse 3+ consecutive newlines to exactly two, so briefing variants differing only in blank-line count match
            while (s.Contains("\n\n\n")) s = s.Replace("\n\n\n", "\n\n");
            return s;
        }

        private static string CollapseWhitespace(string s)
        {
            if (string.IsNullOrEmpty(s)) return s;
            System.Text.StringBuilder sb = new System.Text.StringBuilder(s.Length);
            bool inWs = false;
            foreach (char c in s)
            {
                if (char.IsWhiteSpace(c))
                {
                    if (!inWs) { sb.Append(' '); inWs = true; }
                }
                else
                {
                    sb.Append(c);
                    inWs = false;
                }
            }
            return sb.ToString().Trim();
        }

        private static bool TryExact(string english, out string ru)
        {
            if (EnToRu.TryGetValue(english, out ru)) return true;
            string norm = NormalizeNewlines(english);
            if (norm != english && EnToRu.TryGetValue(norm, out ru)) return true;
            // collapse all whitespace runs (handles newline-count and spacing variants)
            if (english.Length > 30)
            {
                string cw = CollapseWhitespace(english);
                if (cw != english && EnToRu.TryGetValue(cw, out ru)) return true;
                if (EnToRu.TryGetValue(cw, out ru)) return true;
            }
            // some labels come with extra spaces around the text
            string trimmed = norm.Trim();
            if (trimmed != norm && trimmed.Length > 0 && EnToRu.TryGetValue(trimmed, out ru))
            {
                if (norm.Length > 0 && char.IsWhiteSpace(norm[0])) ru = " " + ru;
                if (norm.Length > 0 && char.IsWhiteSpace(norm[norm.Length - 1])) ru = ru + " ";
                return true;
            }
            ru = null;
            return false;
        }

        /// <summary>Every character that appears in the Russian text. Used to fill the font atlases.</summary>
        internal static string AllCharacters()
        {
            if (_chars != null) return _chars;
            HashSet<char> set = new HashSet<char>();
            foreach (KeyValuePair<string, string> kv in EnToRu)
            {
                string v = kv.Value;
                if (v == null) continue;
                for (int i = 0; i < v.Length; i++)
                {
                    char c = v[i];
                    if (c < ' ') continue;
                    set.Add(c);
                }
            }
            StringBuilder sb = new StringBuilder(set.Count);
            foreach (char c in set) sb.Append(c);
            _chars = sb.ToString();
            return _chars;
        }

        private static string _chars;

        internal static string TranslateBack(string russian)
        {
            if (string.IsNullOrEmpty(russian)) return russian;
            string en;
            if (RuToEn.TryGetValue(russian, out en)) return en;
            string norm = russian.Replace("\r\n", "\n").Replace('\r', '\n');
            if (norm != russian && RuToEn.TryGetValue(norm, out en)) return en;
            if (russian.StartsWith("Залп ")) return "Fire Salvo " + russian.Substring("Залп ".Length);
            return russian;
        }

        private static void LoadDictionary()
        {
            try
            {
                using (Stream s = typeof(Ru).Assembly.GetManifestResourceStream("GHPC_Russian.ru.json"))
                {
                    if (s == null)
                    {
                        MelonLogger.Error("[GHPC_Russian] ru.json not found in assembly");
                        return;
                    }
                    using (StreamReader r = new StreamReader(s, Encoding.UTF8))
                    {
                        string json = r.ReadToEnd();
                        Dictionary<string, string> map = MiniJson.ParseObject(json);
                        foreach (KeyValuePair<string, string> kv in map)
                        {
                            if (string.IsNullOrEmpty(kv.Key) || kv.Value == null) continue;
                            EnToRu[kv.Key] = kv.Value;
                            // the game may use \n where the dictionary has \r\n, or the reverse
                            string norm = NormalizeNewlines(kv.Key);
                            if (norm != kv.Key) EnToRu[norm] = kv.Value;
                            // register a whitespace-collapsed variant for long entries (mission briefings) so newline/spacing variants match
                            if (kv.Key.Length > 30)
                            {
                                string cw = CollapseWhitespace(kv.Key);
                                if (!EnToRu.ContainsKey(cw)) EnToRu[cw] = kv.Value;
                            }
                        }
                        foreach (KeyValuePair<string, string> kv in EnToRu)
                        {
                            if (!RuToEn.ContainsKey(kv.Value)) RuToEn[kv.Value] = kv.Key;
                        }
                    }
                }
                MelonLogger.Msg("[GHPC_Russian] загружено строк: " + EnToRu.Count);
            }
            catch (Exception e)
            {
                MelonLogger.Error("[GHPC_Russian] dictionary load failed: " + e);
            }
        }

        private static void LoadSetting()
        {
            try
            {
                if (File.Exists(ConfigPath))
                {
                    string v = File.ReadAllText(ConfigPath).Trim();
                    _enabled = v == "1" || string.Equals(v, "ru", StringComparison.OrdinalIgnoreCase);
                }
            }
            catch (Exception e)
            {
                MelonLogger.Warning("[GHPC_Russian] config read failed: " + e.Message);
            }
        }

        private static void SaveSetting()
        {
            try
            {
                File.WriteAllText(ConfigPath, _enabled ? "1" : "0");
            }
            catch (Exception e)
            {
                MelonLogger.Warning("[GHPC_Russian] config write failed: " + e.Message);
            }
        }
    }
}
