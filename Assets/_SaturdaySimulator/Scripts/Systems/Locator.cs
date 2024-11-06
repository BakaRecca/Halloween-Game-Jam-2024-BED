using UnityEngine;

namespace SaturdaySimulator
{
    public static class Locator
    {
        public static GameManager Game { get; private set; }
        public static AudioController Audio { get; private set; }
        public static GameObject Player { get; private set; }

        public static void ProvideGame(GameManager game)
        {
            Game = game;
        }
        
        public static void ProvideAudio(AudioController audio)
        {
            Audio = audio;
        }

        public static void ProvidePlayer(GameObject player)
        {
            Player = player;
        }
    }
}