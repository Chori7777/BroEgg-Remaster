using UnityEngine;

public class GameplayState : IState
{
    LevelManager levelManager;
    float spawnTimer;

    public GameplayState(LevelManager levelManager) { this.levelManager = levelManager; }

    public void Enter()
    {
        GameFacade.AdvanceWave();
        levelManager.TimeRemaining = levelManager.CurrentWave.Time;
        spawnTimer = levelManager.CurrentWave.WaveRate;

        // Jefe: solo se pide UNA vez, al empezar la oleada
        levelManager.BossAlive = false;
        string bossId = levelManager.CurrentWave.bossId;
        if (!string.IsNullOrEmpty(bossId))
        {
            levelManager.BossAlive = true;
            levelManager.enemySpawnerManager.SpawnBoss(bossId);
        }

        if (CheckpointManager.Instance != null)
        {
            CheckpointManager.Instance.SaveCheckpoint();
        }
    }

    public void UpdateState()
    {
        // Nunca baja de 0: durante la pelea de jefe el reloj se queda clavado en 0
        levelManager.TimeRemaining = Mathf.Max(0f, levelManager.TimeRemaining - Time.deltaTime);

        // El jefe acaba de morir: esperamos a que termine el cartel antes de cerrar la oleada
        if (levelManager.BossDeathDelayActive) return;

        // La oleada no cierra mientras el jefe siga vivo
        if (levelManager.TimeRemaining <= 0 && !levelManager.BossAlive)
        {
            if (levelManager.HasMoreWaves())
            {
                levelManager.shopPanel.gameObject.SetActive(true);
                levelManager.levelStateMachine.ChangeState(levelManager.levelStateMachine.Shop);
            }
            else
            {
                levelManager.levelStateMachine.ChangeState(levelManager.levelStateMachine.Victory);
            }
            return;
        }

        spawnTimer -= Time.deltaTime;

        if (spawnTimer <= 0)
        {
            WaveData wave = levelManager.CurrentWave;
            if (wave.enemyProbabilities != null && wave.enemyProbabilities.Count > 0 && wave.EnemiesPerWave > 0)
            {
                levelManager.enemySpawnerManager.spawnWave(wave.EnemiesPerWave, wave.enemyProbabilities);
            }
            spawnTimer = wave.WaveRate;
        }
    }

    public void Exit() { }
}