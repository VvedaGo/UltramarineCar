using System;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Infrastructure.Services
{
    public sealed class InputSystem : MonoBehaviour
    {
        public event Action MouseDown;

        private void Update()
        {
            EventSystem ui = EventSystem.current;
            if (Input.touchCount > 0)
            {
                for (int i = 0; i < Input.touchCount; i++)
                {
                    Touch touch = Input.GetTouch(i);
                    if (touch.phase != TouchPhase.Began || (ui != null && ui.IsPointerOverGameObject(touch.fingerId)))
                        continue;

                    MouseDown?.Invoke();
                    break;
                }

                return;
            }

            if (Input.GetKeyDown(KeyCode.Space) ||
                (Input.GetMouseButtonDown(0) && (ui == null || !ui.IsPointerOverGameObject())))
                MouseDown?.Invoke();
        }
    }
}
