//--------------------------------------------
//敵を生成するファクトリーをテストするもの
//FactoryTest.cs
//s.nakamura
//--------------------------------------------

using UnityEngine;

public class FactoryTest : MonoBehaviour
{
    [Header("エネミーファクトリー")]
    [SerializeField] private EnemyFactory enemyFactory = null;

    //座標移動用オフセット
    private float positionOffset = -20.0f;

    /// <summary>
    /// 更新
    /// </summary>
    private void Update()
    {
        //Zキーで丸型エネミー生成
        if (Input.GetKeyDown(KeyCode.Z))
        {
            EnemyBase enemy = enemyFactory.CreateEnemy(EnemyKind.Sphere, new Vector3(positionOffset, 0.0f, 0.0f));
            EnemySphere sphereEnemy = enemy as EnemySphere;
            positionOffset += 1.0f;
        }
        //Xキーで立方体型エネミー生成
        else if (Input.GetKeyDown(KeyCode.X))
        {
            EnemyBase enemy = enemyFactory.CreateEnemy(EnemyKind.Cube, new Vector3(positionOffset, 0.0f, 0.0f));
            EnemyCube cubeEnemy = enemy as EnemyCube;   
            positionOffset += 1.0f;
        }
        //Cキーでカプセル型エネミー生成
        else if (Input.GetKeyDown(KeyCode.C))
        {
            EnemyBase enemy = enemyFactory.CreateEnemy(EnemyKind.Capsule, new Vector3(positionOffset, 0.0f, 0.0f));
            EnemyCapsule capsuleEnemy = enemy as EnemyCapsule;
            positionOffset += 1.0f;
        }
    }
}