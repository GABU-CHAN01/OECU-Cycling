using UnityEngine;

/// <summary>
/// 追従カメラ - プレイヤーの後ろをゆっくりついてくる
/// </summary>
public class ThirdPersonCamera : MonoBehaviour
{
    [Header("追従対象")]
    public Transform target;  // 追いかける対象（プレイヤー）

    [Header("カメラ位置")]
    public float distance = 5f;  // 後ろへの距離
    public float height = 3f;    // 高さ

    [Header("視点設定")]
    public float lookAhead = 5f;  // プレイヤーの前方何メートルを見るか

    [Header("追従のラグ")]
    public float positionLag = 5f;   // 位置の追従速度（小さいほど遅い）
    public float rotationLag = 5f;   // 回転の追従速度（小さいほど遅い）

    void Start()
    {
        // ターゲットが設定されていない場合、Playerタグを探す
        if (target == null)
        {
            GameObject player = GameObject.FindGameObjectWithTag("Player");
            if (player != null)
            {
                target = player.transform;
            }
        }
    }

    void LateUpdate()
    {
        if (target == null) return;

        // --- 目標位置を計算 ---
        Vector3 backDirection = -target.forward;
        Vector3 targetPosition = target.position 
                               + backDirection * distance 
                               + Vector3.up * height;

        // --- ゆっくり目標位置に近づく（ラグ） ---
        transform.position = Vector3.Lerp(
            transform.position,    // 今の位置
            targetPosition,        // 目標位置
            positionLag * Time.deltaTime  // どれくらい近づくか
        );

        // --- 目標の向きを計算 ---
        Vector3 lookTarget = target.position + target.forward * lookAhead;
        Vector3 lookDirection = lookTarget - transform.position;
        Quaternion targetRotation = Quaternion.LookRotation(lookDirection);

        // --- ゆっくり目標の向きに近づく（ラグ） ---
        transform.rotation = Quaternion.Lerp(
            transform.rotation,    // 今の向き
            targetRotation,        // 目標の向き
            rotationLag * Time.deltaTime  // どれくらい近づくか
        );
    }
}
