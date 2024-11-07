using UnityEngine;

namespace SaturdaySimulator
{
    public static class Locator
    {
        public static GameManager Game { get; private set; }
        public static AudioController Audio { get; private set; }
        // public static GameObject Player { get; private set; }
        
        public static GameSettings GameSettings { get; private set; }
        
        public static PlayerSave PlayerSave { get; private set; }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void Initialize()
        {
            // Debug.Log($"[{nameof(Locator)}] Initializing...");
            GameSettings = new GameSettings();
            PlayerSave = new PlayerSave();
            // Debug.Log($"[{nameof(Locator)}] Initialized!");
        }

        public static void ProvideGame(GameManager game)
        {
            Game = game;
            // Debug.Log($"Game provided! {Game.name}");
        }
        
        public static void ProvideAudio(AudioController audio)
        {
            Audio = audio;
            // Debug.Log($"Audio provided! {Audio.name}");
        }

        // public static void ProvidePlayer(GameObject player)
        // {
        //     Player = player;
        //     // Debug.Log(Player == null ? $"Player is removed from Locator!" : $"Player provided! {Player.name}");
        // }
    }
}