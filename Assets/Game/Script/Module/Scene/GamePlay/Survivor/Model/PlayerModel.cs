using UnityEngine;
using Agate.MVC.Base;

namespace Roguelike.Module.Player {
    public class PlayerModel : BaseModel, IPlayerModel
    {
        public float CurrentHealth { get; private set; }
        public float MaxHealth { get; private set; } = 10f;
        // Maximum health before bonuses.
        public float BaseMaxHealth { get; private set; } = 10f;
        public float InvulnerableUntil { get; private set; }
        public int Experience { get; private set; }
        public int Level { get; private set; } = 1;
        public float Speed { get; private set; } = 5f;
        public float MagnetRange { get; private set; } = 2f;

        // Experience bonuses give fractions; they are kept until they add up to a whole point.
        private float _partialExperience;

        public void TakeDamage(float damage)
        {
            CurrentHealth -= damage;
            SetDataAsDirty();
        }

        public void SetInvulnerableUntil(float time)
        {
            InvulnerableUntil = time;
            SetDataAsDirty();
        }

        public void SetHealth(float value)
        {
            BaseMaxHealth = value;
            MaxHealth = value;
            CurrentHealth = value;
            SetDataAsDirty();
        }

        // Extra maximum health is also healed; losing maximum health only cuts what is above it.
        public void ChangeMaxHealth(float value)
        {
            if (value > MaxHealth) CurrentHealth += value - MaxHealth;
            MaxHealth = value;
            CurrentHealth = Mathf.Min(CurrentHealth, MaxHealth);
            SetDataAsDirty();
        }

        public void SetMagnetRange(float value)
        {
            MagnetRange = value;
            SetDataAsDirty();
        }

        public void RestoreMaxHealth()
        {
            CurrentHealth = MaxHealth;
            SetDataAsDirty();
        }

        public void Heal(float value) {
            if (CurrentHealth + value > MaxHealth) {
                CurrentHealth = MaxHealth;
            }
            else
            {
                CurrentHealth += value;
            }
            
            SetDataAsDirty();
        }

        public void IncreaseMaxHealth(float value) {
            MaxHealth += value;
            SetDataAsDirty();
        }

        public void AddExperience(float exp) {
            _partialExperience += exp;
            // The small margin stops rounding errors such as 0.9999 from losing a point.
            int wholePoints = Mathf.FloorToInt(_partialExperience + 0.001f);
            _partialExperience -= wholePoints;
            Experience += wholePoints;
            SetDataAsDirty();
        }

        public void SubstractExperience(int exp)
        {
            Experience -= exp;
            SetDataAsDirty();
        }

        public void AddSpeed(int value) {
            Speed += value;
            SetDataAsDirty();
        }

        public void LevelUp() {
            Level++;
            SetDataAsDirty();
        }

    }

}
