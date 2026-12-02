//--------------------------------------------
//敵を生成するファクトリー
//EnemyFactory.cs
//s.nakamura
//--------------------------------------------

//ファクトリーは生成するものをまとめて管理するもの
//これがあればこいつのメソッドを呼ぶだけで、いろんな敵を生成できる
//要素をできる限りまとめて管理するのがファクトリーの役割
//stuticなメソッドにしてしまうと、インスタンスを生成しなくても呼べるようになるけど、
//インスタンスを生成してから呼ぶようにしたほうが、いろんな敵を生成するのに便利になる…ってVisualStudioの人が言ってた
//キャストは型をほかの型に変換するやつだよ
//ObjectPoolとも併用して使えるらしい

using UnityEngine;

/// 敵の種類の列挙型
public enum EnemyKind : int
{
    Sphere = 0,
    Cube,
    Capsule
}

/// <summary>
/// 敵生成ファクトリー
/// </summary>
public class EnemyFactory : MonoBehaviour
{
    [Header("丸型エネミープレハブ")]
    [SerializeField] private EnemySphere sphereEnemy = null;

    [Header("立方体型エネミープレハブ")]
    [SerializeField] private EnemyCube cubeEnemy = null;

    [Header("カプセル型エネミープレハブ")]
    [SerializeField] private EnemyCapsule capsuleEnemy = null;

    /// <summary>
    /// エネミー生成のアクセサ
    /// </summary>
    public EnemyBase CreateEnemy(EnemyKind kind, Vector3 position)
    {
        //返却用インスタンス
        EnemyBase enemyInstance = null;

        //エネミー生成別メソッド切り替え
        switch (kind)
        {
            //Sohere型エネミー生成
            case EnemyKind.Sphere:
                enemyInstance = CreateSphereEnemy();
                break;
            //Cube型エネミー生成
            case EnemyKind.Cube:
                enemyInstance = CreateCubeEnemy();
                break;
            //Capsule型エネミー生成
            case EnemyKind.Capsule:
                enemyInstance = CreateCapsuleEnemy();
                break;
            //どれでもない場合はエラー
            default:
                Debug.LogError("指定された敵の種類が不正です");
                break;
        }
        //生成したエネミーの座標を指定された座標にする
        enemyInstance.transform.position = position;

        return enemyInstance;
    }

    /// <summary>
    /// 丸型エネミー生成
    /// </summary>
    private EnemySphere CreateSphereEnemy()
    {
        return Instantiate(sphereEnemy);
    }
    
    /// <summary>
    /// 丸型エネミー生成
    /// </summary>
    private EnemyCube CreateCubeEnemy()
    {
        return Instantiate(cubeEnemy);
    }

    /// <summary>
    /// カプセル型エネミー生成
    /// </summary>
    private EnemyCapsule CreateCapsuleEnemy()
    {
        return Instantiate(capsuleEnemy);
    }
}
