using DG.Tweening;
using UnityEngine;

namespace SaturdaySimulator
{
    public static class Locator
    {
        #region Variables
        
        public static SceneHandler Scene { get; private set; }
        public static GameSettings Settings { get; private set; }
        public static PlayerSave PlayerSave { get; private set; }
        public static AudioController Audio { get; private set; }
        public static GameManager Game { get; private set; }
        
        #endregion

        #region Initialize

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void Initialize()
        {
            // Debug.Log($"[{nameof(Locator)}] Initializing...");
            Settings = new GameSettings();
            PlayerSave = new PlayerSave();
            // Debug.Log($"[{nameof(Locator)}] Initialized!");

            DOTween.KillAll();
        }
        
        #endregion

        #region Providers
        
        public static void ProvideSceneLoader(SceneHandler sceneHandler)
        {
            Scene = sceneHandler;
            // Debug.Log($"SceneHandler provided! {Scene.name}");
        }
        
        public static void ProvideAudio(AudioController audio)
        {
            Audio = audio;
            // Debug.Log($"Audio provided! {Audio.name}");
        }

        public static void ProvideGame(GameManager game)
        {
            Game = game;
            // Debug.Log($"Game provided! {Game.name}");
        }
        
        #endregion
    }
}