# C# × Unity 初学者クイックリファレンス

## 基本構文

| 記法 | 意味 | 例 |
|---|---|---|
| `class` | 状態とメソッドをまとめる型 | `public class WorkshopSpinner` |
| `:` | クラスの継承などを表す | `: MonoBehaviour` |
| `private` | 他クラスからの直接参照を制限 | `private float speed` |
| `public` | 公開する型・メンバー | `public class` |
| `float` | 小数型 | `30f` |
| `int` | 整数型 | `3` |
| `bool` | 真偽値 | `true / false` |
| `string` | 文字列 | `"Hello"` |
| `[SerializeField]` | Unityのシリアライズ対象にしInspectorに表示 | `private float speed = 30f;` |
| `void` | 戻り値なし | `void Update()` |
| `if (...)` | 条件分岐 | `if (!enabled) return;` |

## Unityの代表的なもの

| API | 役割 |
|---|---|
| `MonoBehaviour` | UnityのGameObjectにComponentとして付けられるスクリプトの基底クラス |
| `Awake()` | オブジェクト初期化時などに呼ばれる |
| `Start()` | 有効な状態で初期更新前に呼ばれる |
| `Update()` | 通常毎フレーム呼ばれる |
| `Time.deltaTime` | 前フレームからの経過秒 |
| `transform` | 取り付け先GameObjectのTransform |
| `transform.Rotate(...)` | 回転させる |
| `Debug.Log(...)` | Unity Consoleへログを書く |

## 画面から見る関係

```text
Project：WorkshopSpinner.cs
   ↓ C#がコンパイルされる
Hierarchy：ExerciseCube
   ↓ ComponentをAdd
Inspector：WorkshopSpinner (Script)
   ├ Rotation Speed（float）
   └ Rotate Enabled（bool）
   ↓ Play
Game：Cubeが回転／停止
```

## 典型的なエラー

- Class名とファイル名が異なる → Componentとして追加できない原因になる
- 同名のclassを2ファイルに置いた → `CS0101`などの重複定義
- 末尾の`}`不足 → 構文エラー（`CS1513`など）
- `UnityEngine`を`using`していない → Unity型が見つからないことがある
- C#を保存してもSceneで動かない → GameObjectへComponentを取り付けたか確認
- Play中のInspector編集 → 停止すると保存前の値に戻ることがある

## Copilotに聞く順番

1. 「いまのコードを説明。変更禁止」
2. 「変更対象・期待結果・変更禁止範囲を明示して最小差分を提案」
3. 「diffをレビュー。実在しないAPI・余計な変更なし」
4. 「Unity Console・Gameで確認。失敗したら原因だけ説明させる」

**最も大切な区別：** C#ソースの保存、UnityのComponent付与、Sceneの保存、Playでの実行は別操作です。
