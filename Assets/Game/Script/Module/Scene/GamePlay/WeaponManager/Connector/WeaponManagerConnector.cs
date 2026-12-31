using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Agate.MVC.Base;
using Roguelike.Message;

namespace Roguelike.Module.Weapon 
{
    public class WeaponManagerConnector : BaseConnector
    {
        WeaponManagerController _weaponManager;

        protected override void Connect()
        {
            Subscribe<ShowPowerUpOptionsMessage>(_weaponManager.OnShowPowerUpOptions);
            Subscribe<PowerUpSelectedMessage>(_weaponManager.UpdateWeapons);
            Subscribe<StatsChangedMessage>(_weaponManager.OnStatsChanged);
            Subscribe<GameOverMessage>(_weaponManager.OnGameOver);
        }

        protected override void Disconnect()
        {
            Unsubscribe<ShowPowerUpOptionsMessage>(_weaponManager.OnShowPowerUpOptions);
            Unsubscribe<PowerUpSelectedMessage>(_weaponManager.UpdateWeapons);
            Unsubscribe<StatsChangedMessage>(_weaponManager.OnStatsChanged);
            Unsubscribe<GameOverMessage>(_weaponManager.OnGameOver);
        }
    }
}


