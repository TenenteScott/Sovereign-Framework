using System;
using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;

namespace UnityStandardAssets.Utility
{
    public class EventSystemChecker : MonoBehaviour
    {
        // Use this for initialization
        void Awake ()
        {
            if(!FindAnyObjectByType<EventSystem>())
            {
                GameObject obj = new GameObject("EventSystem");
                obj.AddComponent<EventSystem>();
                
                // O forceModuleActive foi removido aqui, pois o StandaloneInputModule 
                // agora funciona automaticamente em todas as plataformas sem precisar ser forçado.
                obj.AddComponent<StandaloneInputModule>(); 
            }
        }
    }
}