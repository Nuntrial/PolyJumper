using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    [SerializeField, Header("敵オブジェクト")]
    private GameObject _enemy;

    private Player _player;
    private GameObject _enemyObj;
    private Camera _camera;

    // 前フレームでカメラ内だったか
    private bool _wasInCamera = false;

    void Start()
    {
        _player = FindObjectOfType<Player>();
        _camera = Camera.main;
    }

    void Update()
    {
        SpawnEnemy();
    }

    private void SpawnEnemy()
    {
        if (_player == null) return;
        if (_camera == null) return;
        if (_enemy == null) return;

        Vector3 playerPos = _player.transform.position;

        Vector3 cameraMaxPos =
            _camera.ScreenToWorldPoint(new Vector3(Screen.width, Screen.height, 0f));

        float enemyHalfHeight =
            _enemy.GetComponent<SpriteRenderer>().bounds.extents.y;

        float distance = Mathf.Abs(transform.position.y - playerPos.y);
        float spawnDistance = cameraMaxPos.y - playerPos.y + enemyHalfHeight;

        bool isInCamera = distance <= spawnDistance;

        // カメラ外へ出た瞬間
        if (_wasInCamera && !isInCamera)
        {
            if (_enemyObj != null)
            {
                Destroy(_enemyObj);
                _enemyObj = null;
            }
        }

        // カメラ内へ入った瞬間
        if (!_wasInCamera && isInCamera)
        {
            if (_enemyObj == null)
            {
                _enemyObj = Instantiate(_enemy, transform.position, Quaternion.identity);

                Enemy enemyScript = _enemyObj.GetComponent<Enemy>();
                if (enemyScript != null)
                {
                    enemyScript.SetSpawner(this);
                }
            }
        }

        _wasInCamera = isInCamera;
    }

    public void NotifyEnemyDead(GameObject deadEnemy)
    {
        if (_enemyObj == deadEnemy)
        {
            _enemyObj = null;
        }
    }
}