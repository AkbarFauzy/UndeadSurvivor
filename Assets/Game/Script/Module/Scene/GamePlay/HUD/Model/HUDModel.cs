using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using Agate.MVC.Base;
using Roguelike.Module.Weapon;

namespace Roguelike.Module.HUD 
{
    public class HUDModel : BaseModel, IHUDModel
    {
        public int Level { get; private set; } = 1;
        public float Time { get; private set; }
        public List<PowerUpCardController> PowerUpCards { get; private set; } = new List<PowerUpCardController>();

        public float Health { get; private set; }
        public float MaxHealth { get; private set; }
        public IReadOnlyCollection<WeaponController> Weapons { get; private set; } = new WeaponController[0];

        public int PendingPowerUps { get; private set; }

        public void SetPendingPowerUps(int count)
        {
            PendingPowerUps = count;
            SetDataAsDirty();
        }

        public void SetHealth(float health, float maxHealth)
        {
            Health = Mathf.Max(0f, health);
            MaxHealth = maxHealth;
            SetDataAsDirty();
        }

        public void SetWeapons(IReadOnlyCollection<WeaponController> weapons)
        {
            Weapons = weapons;
            SetDataAsDirty();
        }

        public void SetLevel(int lvl)
        {
            Level = lvl;
            SetDataAsDirty();
        }

        public void AddTime(float time)
        {
            Time += time;
            SetDataAsDirty();
        }
    }

}

