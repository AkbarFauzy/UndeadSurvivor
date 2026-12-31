using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Agate.MVC.Base;

namespace Roguelike.Module.Exp{
    public class ExpOrbModel : BaseModel, IExpOrbModel
    {
        public Transform Player { get; private set; }
        public int Experience { get; private set; } = 1;
        // Faster than the player (5), so a running player is still caught.
        public float Speed { get; private set; } = 8f;

        public void SetPlayer(Transform player) {
            Player = player;
            SetDataAsDirty();
        }

        public void SetExperience (int experience)
        {
            Experience = experience;
            SetDataAsDirty();
        }

    }
}


