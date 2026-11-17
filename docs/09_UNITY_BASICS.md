# 09. Unity入門：Web/CMSエンジニア向け説明資料

## 1. Unityとは

Unityは3D/2D空間やインタラクティブアプリを制作するためのゲームエンジン／統合Editor。**3D配置を編集するUnity Editor**と、**実行時の振る舞いを書くC#スクリプト**を組み合わせる。初回教材は3Dモデル生成AIではなく、**GitHub CopilotがC#コードを変更 → Unity Editorでシーンを再生成**する方式。

## 2. Unityの画面：必ず見せる5つ

| ウィンドウ | できること | 例 |
| --- | --- | --- |
| Hierarchy | 現在のScene内にあるオブジェクト一覧 | `01 - Work Desks`を展開してDeskを見る |
| Scene | 3D空間を編集者視点で見る | カメラを自由に動かして配置確認 |
| Game | 実行時のCameraの映像 | WASDでオフィスを歩く |
| Inspector | 選択したオブジェクトの設定を見る | Transform、Material、Componentの値を見る |
| Project | プロジェクト内のアセットを見る | `Assets/VirtualOffice/Materials`を開く |
| Console | エラー、警告、ログを確認 | 赤エラーがあればPlay前に確認 |

## 3. 重要な7概念

**Scene（シーン）**：空間とそこに存在するオブジェクトを保存した単位。今回の `OfficeStarter.unity` / `Office_YourName.unity`。

**GameObject（ゲームオブジェクト）**：シーン内の物体やカメラ、ライトなどの基本単位。`Desk A`、`Back Wall`、`Directional Light`。

**Component（コンポーネント）**：GameObjectに能力や属性を付ける部品。`Transform`、`MeshRenderer`、`Collider`、`Camera`、`OfficePlayerController`など。

**Transform**：位置 (Position)、回転 (Rotation)、大きさ (Scale)。Unityの位置指定は基本的に X（左右）、Y（上下）、Z（奥行き）。

**Material（マテリアル）**：物体の表面の見え方。今回の `M_Wall.mat` は壁の色などを管理。

**Prefab（プレハブ）**：再利用できるオブジェクトのテンプレート。今回のスターターは**Prefabを使わず**、C#でPrimitive（Cube/Sphere/Cylinder）をその場で生成している。次回の発展課題に適する。

**Script/MonoBehaviour**：C#で動作を定義する仕組み。今回の `OfficePlayerController` は `Awake`, `Start`, `Update` などのイベント関数を使う。

## 4. 今回のファイルを具体的に読む

```text
Assets/
  VirtualOffice/
    Editor/
      OfficeSceneBuilder.cs       # Editorでメニューから実行する生成コード
    Scripts/
      OfficePlayerController.cs   # Play中にプレイヤーを動かすコード
    Scenes/
      OfficeStarter.unity         # 共有スターターシーン（再生成で上書き）
      Office_YourName.unity       # 個人の別名保存シーン
    Materials/
      M_Wall.mat / M_Blue.mat ... # 描画用Material
Packages/
  manifest.json                   # Unityの依存パッケージ一覧
ProjectSettings/
  ProjectVersion.txt              # Unity Editorバージョン情報
.github/
  copilot-instructions.md         # Copilotに渡す共通ガイド
```

`.meta` ファイルは上記のアセットに付く参照情報。Git管理では元アセットとセットにする。

## 5. CMS/Drupalとの対比（完全な対応ではない）

| Web/CMSで見慣れた考え | Unityで近い考え | 違い |
| --- | --- | --- |
| ページの表示構成 | Scene | Sceneは3D空間全体を保持する |
| UIコンポーネント | GameObject + Component | 3D位置・カメラ・物理的な当たり判定も持つ |
| 共通UI部品 | Prefab | 配置とComponent設定も再利用できる |
| テーマの色や見た目 | Material | Shaderを通して表面の見え方を制御 |
| PHP/JSの振る舞い | C# MonoBehaviour | `Update()` はフレームごとに呼ばれる |
| ブラウザでの確認 | Unity Play / Game | 実際の動作とEditorを同じ環境で往復する |

## 6. プログラムが何をしているか

`OfficeSceneBuilder.cs` は `MenuItem` で `Tools > Virtual Office > Build Starter Office` を追加する **Editor専用コード**。机や壁を `GameObject.CreatePrimitive` 等で作り、Sceneに保存する。

`OfficePlayerController.cs` は実行中に移動を処理する **MonoBehaviour**。`CharacterController` を使って移動し、カメラを回転して一人称視点を実現。プレイヤーは毎フレーム `Update()` を使って入力を読む。

**図式**：`Copilot → C#修正 → Unity再コンパイル → Builderでシーン生成 → Game/Playで動作確認`

## 7. 初学者が混同しやすい違い

- **Scene vs Game**：編集画面と実行画面は違う。
- **Editor変更 vs Play中の変更**：Play中のScene編集は基本的に停止時に元へ戻る。保存したい変更はPlayを止めて行う。
- **C#ソース変更 vs 保存済みScene**：Builderのソースを修正しても既存Sceneには自動反映されない。再実行が必要。
- **C#のMaterial初期値 vs `.mat`**：既存Materialは再利用されるため、初期色の変更だけでは反映されない。
- **個人用Scene vs OfficeStarter**：前者は手作業用、後者は再生成される共有テンプレート。

## 8. 5分のデモの型

1. Hierarchyで `Desk A > Top` を選ぶ。
2. InspectorでTransformとRendererを見せる。
3. Projectの `M_Wood.mat` を開き色を確認。
4. `OfficeSceneBuilder.cs` で `Desk(deskArea, "Desk A", ...)` を示す。
5. Playで歩く。終了後にConsoleを見せる。

公式：
- https://docs.unity.com/en-us/engine/6000.3/manual/working-with-gameobjects
- https://docs.unity.cn/Documentation/Manual/scenes-working-with.html
- https://docs.unity.cn/Manual/GameView.html
