using System;
using UnityEngine;

namespace kuRomek.SimpleVG
{
    [Serializable]
    public struct SoundEffect
    {
        public AudioClip SoundClip;
        public Vector2 PitchRange;
        public Vector3 Position;
    }
}