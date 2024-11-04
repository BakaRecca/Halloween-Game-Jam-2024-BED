using UnityEngine;

namespace Baka.Utilities
{
    public static class ColorPalette
    {
        public static readonly string Try = $"#{ColorUtility.ToHtmlStringRGB(new Color(0.8f,0.8f,0.8f))}";
        public static readonly string Success = $"#{ColorUtility.ToHtmlStringRGB(new Color(0.2f,1.0f,0.2f))}";
        public static readonly string Positive = $"#{ColorUtility.ToHtmlStringRGB(new Color(0.1f,1.0f,0.5f))}";
        public static readonly string Updated = $"#{ColorUtility.ToHtmlStringRGB(new Color(1.0f,1.0f,0.5f))}";
        public static readonly string Negative = $"#{ColorUtility.ToHtmlStringRGB(new Color(1.0f,0.4f,0.4f))}";
        public static readonly string Exception = $"#{ColorUtility.ToHtmlStringRGB(new Color(1.0f,0.2f,0.2f))}";
        public static readonly string Host = $"#{ColorUtility.ToHtmlStringRGB(new Color(0.5f,0.7f,1.0f))}";
    }
}