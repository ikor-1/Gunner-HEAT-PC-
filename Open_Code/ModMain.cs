using System;
using System.Collections.Generic;
using MelonLoader;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

[assembly: MelonInfo(typeof(GHPC_Russian.ModMain), "GHPC Rusificator", "1.0.0", "ZVerOboy125", null)]
[assembly: MelonGame(null, null)]

namespace GHPC_Russian
{
    public class ModMain : MelonMod
    {
        private readonly List<float> _sweeps = new List<float>();
        private float _nextSweep;

        public override void OnInitializeMelon()
        {
            Ru.Init();
            Translator.Install();
            PlanSweeps(6f);
            MelonLogger.Msg("[GHPC_Russian] ready, lang=" + (Ru.Enabled ? "ru" : "en") + ", entries=" + Ru.EnToRu.Count);
        }

        public override void OnSceneWasLoaded(int buildIndex, string sceneName)
        {
            PlanSweeps(8f);
        }

        public override void OnUpdate()
        {
            float now = Time.unscaledTime;
            if (now >= _nextSweep)
            {
                _nextSweep = now + 1.0f;
                Translator.Sweep();
            }
            if (_sweeps.Count == 0) return;
            for (int i = _sweeps.Count - 1; i >= 0; i--)
            {
                if (now < _sweeps[i]) continue;
                _sweeps.RemoveAt(i);
                Translator.Sweep();
            }
        }

        private void PlanSweeps(float seconds)
        {
            float now = Time.unscaledTime;
            _nextSweep = now + 0.5f;
            _sweeps.Clear();
            _sweeps.Add(now + 0.1f);
            _sweeps.Add(now + 0.3f);
            _sweeps.Add(now + 0.6f);
            _sweeps.Add(now + 1.2f);
            _sweeps.Add(now + seconds);
        }
    }
}
