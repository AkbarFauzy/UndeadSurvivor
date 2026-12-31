using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Agate.MVC.Base;
using Roguelike.Module.MapProgress;
using Roguelike.Module.Enemy;
using Roguelike.Message;
using Roguelike.Module.CharacterSprite;


namespace Roguelike.Module.EnemySpawner {
    public class EnemySpawnerController : ObjectController<EnemySpawnerController, EnemySpawnerModel, IEnemySpawnerModel, EnemySpawnerView>
    {
        private MapProgressController _mapProgress;
        private GameObject _finalBoss;

        public override IEnumerator Finalize()
        {
            yield return base.Finalize();
        }
        public override void SetView(EnemySpawnerView view)
        {
            base.SetView(view);
            _model.SetPlayer(GameObject.FindGameObjectWithTag("Player").transform);
            _view.SetCallbacks(OnTimer);
            InitPoolObject();
        }

        private void InitPoolObject()
        {
            MapScriptableObject map = _mapProgress.Model.Selected;
            MapEffects effects = _mapProgress.Model.Effects;
            foreach (var mapEnemy in map.Enemies) {
                EnemySpawnerScriptableObject _enemy = mapEnemy.Enemy;
                List<GameObject> EnemyInWaiting = new List<GameObject>();
                float count = _enemy.IsRespawn ? effects.EnemyCount : 1f;
                int poolSize = Mathf.CeilToInt(_enemy.PoolSize * count);
                for (int i = 0; i < poolSize; i++)
                {
                    GameObject enemyPrefab = _enemy.EnemyPrefab;
                    EnemyModel enemyModel = new EnemyModel();
                    GameObject enemy = Object.Instantiate(enemyPrefab, _view.transform);
                    EnemyView enemyView = enemy.GetComponent<EnemyView>();
                    EnemyController enemyController = new EnemyController();
                    InjectDependencies(enemyController);
                    enemyModel.Init(_enemy, map, effects);
                    enemyController.Init(enemyModel, enemyView, this);
                    EnemyInWaiting.Add(enemy);
                    enemy.SetActive(false);
                    if (mapEnemy.IsFinalBoss) _finalBoss = enemy;
                }
                _view.StartCoroutine(SpawnEnemies(EnemyInWaiting, _enemy, mapEnemy.SpawnAt, count));
            }
        }
        private IEnumerator SpawnEnemies(List<GameObject> enemies, EnemySpawnerScriptableObject stat, float spawnAt, float count) {
            yield return new WaitForSeconds(spawnAt);

            if (stat.IsRespawn)
            {
                float firstSpawnTime = Time.time;
                while (true)
                {
                    // Dead enemies are inactive, so they are reused here once the target allows it.
                    int alive = enemies.FindAll(enemy => enemy.activeSelf).Count;
                    if (alive < stat.GetTargetAlive(Time.time - firstSpawnTime) * count)
                    {
                        SpawnEnemy(enemies.Find(enemy => !enemy.activeSelf));
                    }
                    yield return new WaitForSeconds(stat.SpawnInterval / count);
                }
            }

            foreach (var enemy in enemies) {
                SpawnEnemy(enemy);
            }
            yield break;
        }

        Vector2 GenerateRandomSpawnPosition()
        {
            Vector2 offset = Vector2.zero;
            // The camera stops at the arena edge, so a point 20 units away can still be on screen there.
            for (int attempt = 0; attempt < 10; attempt++)
            {
                offset = GenerateRandomOffset();
                if (!IsOnScreen(_model.SpawnPoint + offset)) break;
            }
            return offset;
        }

        // Picks one side of a square ring: one axis is pushed out of view, the other is free.
        private Vector2 GenerateRandomOffset()
        {
            float side = Random.Range(0, 2) == 0 ? 1f : -1f;
            if (Random.Range(0, 2) == 0)
            {
                return new Vector2(
                    side * Random.Range(_model.MinXSpawnPoint, _model.MaxXSpawnPoint),
                    Random.Range(-_model.MaxYSpawnPoint, _model.MaxYSpawnPoint));
            }
            return new Vector2(
                Random.Range(-_model.MaxXSpawnPoint, _model.MaxXSpawnPoint),
                side * Random.Range(_model.MinYSpawnPoint, _model.MaxYSpawnPoint));
        }

        private bool IsOnScreen(Vector2 position)
        {
            Camera camera = Camera.main;
            if (camera == null) return false;

            Vector3 viewport = camera.WorldToViewportPoint(position);
            return viewport.x > 0f && viewport.x < 1f && viewport.y > 0f && viewport.y < 1f;
        }

        private void SpawnEnemy(GameObject enemy)
        {
            _model.SetSpawnPoint(_model.Player.position);
            Vector2 spawnPosition = GenerateRandomSpawnPosition();
            enemy.transform.localPosition = _model.SpawnPoint + spawnPosition;
            enemy.SetActive(true);
            _model.AddEnemy(enemy);
        }

        public void OnEnemyDied(EnemyDefeatedMessage message) {
            GameObject enemy = message.Enemy;
            _model.RemoveEnemy(enemy);
            if (enemy.TryGetComponent(out DeathEffect death)) death.Play();
            enemy.SetActive(false);
            if (enemy == _finalBoss) Publish<GameWonMessage>(new GameWonMessage());
        }

        public bool TryGetNearestEnemy(Vector2 from, out Vector2 position)
        {
            return _model.TryGetNearestEnemy(from, out position);
        }

        public void OnTimer() {
            _model.AddTime();
        }

        public void OnGameOver(GameOverMessage message)
        {

        }


    }
}

