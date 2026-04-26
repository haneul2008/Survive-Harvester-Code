using System;
using Code.HN.Players;
using UnityEngine;

namespace Code.HN.ETC
{
    public class MouseTracker : MonoBehaviour
    {
        [SerializeField] private PlayerInputSo input;

        private void Update()
        {
            transform.position = input.MouseWorldPos;
        }
    }
}