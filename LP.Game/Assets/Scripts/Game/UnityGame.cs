using System.Collections.Generic;
using System.Linq;
using LP;
using LP.GameModes;
using LP.GameModes.Tumble;
using LP.Services;
using UnityEngine;

namespace Assets.Scripts {
    public class UnityGame : MonoBehaviour {
        
        public static UnityGame Instance;

        public IClickAction ClickAction { get; set; } = IClickAction.None;
        public TumbleGame Game { get; } = new();        
        public IBoard Board => Game.Board;        
        public IPlayer Player => Game.Player;        
        public IGameContext GameContext { get; }
        public IDictionary<string, UnityConstruction> Constructions { get; }
        
        public UnityGame() {
            Instance = this;
            GameContext = new GameContext(typeof(UnityGame).Assembly);
            Constructions = UnityConstructions.CreateForTumble(GameContext).ToDictionary(kv => kv.Id, kv => kv);
        }
        
        void Start()
        {
        
        }

        void Update()
        {
            if (Input.GetMouseButtonUp(1)) {
                ClickAction = IClickAction.None;
            }
            if (Input.GetMouseButtonUp(0)) {
                ClickAction.OnClick();
                ClickAction = IClickAction.None;
            }
        }
    }
}