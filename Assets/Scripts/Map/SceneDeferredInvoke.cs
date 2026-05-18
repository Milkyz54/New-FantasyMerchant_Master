using System;
using System.Collections;
using UnityEngine;

namespace FantasyMerchant.Map
{
    /// <summary>Runs a one-shot callback on the next frame (runtime-safe alternative to Editor delayCall).</summary>
    internal sealed class SceneDeferredInvoke : MonoBehaviour
    {
        private Action callback;

        public static void NextFrame(Action action)
        {
            if (action == null)
            {
                return;
            }

            GameObject host = new GameObject(nameof(SceneDeferredInvoke));
            SceneDeferredInvoke runner = host.AddComponent<SceneDeferredInvoke>();
            runner.callback = action;
        }

        private IEnumerator Start()
        {
            yield return null;
            callback?.Invoke();
            Destroy(gameObject);
        }
    }
}
