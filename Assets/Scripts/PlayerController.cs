using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// プレイヤー操作 - レースゲーム風（重力付き）
/// W/S: 前進・後退（向いている方向に進む）
/// A/D: 左右に回転
/// </summary>
[RequireComponent(typeof(CharacterController))]
public class PlayerController : MonoBehaviour
{
    [Header("移動設定")]
    public float moveSpeed = 5f;        // 前進・後退の速度
    public float rotateSpeed = 120f;    // 回転の速度（度/秒）

    [Header("重力設定")]
    public float gravity = -9.81f;        // 重力の強さ（マイナス値で下向き）

    // 内部変数
    private CharacterController controller;
    private Vector3 velocity;           // 現在の速度（主にY軸の落下速度を管理）
    private bool isGrounded;            // 地面に接触しているか

    void Start()
    {
        // CharacterControllerコンポーネントを取得
        controller = GetComponent<CharacterController>();
    }

    void Update()
    {
        // キーボード入力を取得
        Keyboard keyboard = Keyboard.current;
        if (keyboard == null) return;

        // --- 地面判定 ---
        // CharacterControllerの組み込み判定を使用
        isGrounded = controller.isGrounded;

        // 地面に接触している場合、落下速度をリセット
        if (isGrounded && velocity.y < 0)
        {
            velocity.y = -2f;  // 少しだけ下向きの力を維持（地面に吸着させる）
        }

        // --- 回転（A/D） ---
        float rotateInput = 0f;
        if (keyboard.aKey.isPressed) rotateInput -= 1f;  // 左回転
        if (keyboard.dKey.isPressed) rotateInput += 1f;  // 右回転

        // Y軸を中心に回転
        transform.Rotate(0f, rotateInput * rotateSpeed * Time.deltaTime, 0f);

        // --- 移動（W/S） ---
        float moveInput = 0f;
        if (keyboard.wKey.isPressed) moveInput += 1f;   // 前進
        if (keyboard.sKey.isPressed) moveInput -= 1f;   // 後退

        // 水平方向の移動ベクトルを計算
        Vector3 move = transform.forward * moveInput * moveSpeed;

        // --- 重力を適用 ---
        // 物理公式: v = v0 + a * t
        velocity.y += gravity * Time.deltaTime;

        // --- 最終的な移動を適用 ---
        // 水平移動 + 垂直移動（重力）を合成
        Vector3 finalMove = move + new Vector3(0, velocity.y, 0);
        controller.Move(finalMove * Time.deltaTime);
    }
}
