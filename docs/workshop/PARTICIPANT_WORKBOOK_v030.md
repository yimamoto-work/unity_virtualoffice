# Unity × GitHub Copilot 実践ハンズオン — 参加者ワークブック

**対象**：Unity・C#初学者（一般的なプログラミング経験があればよい）  
**教材基準**：Virtual Office Lite v0.3.0／Unity Editor 6000.6.9f1  
**推奨時間**：160分（環境構築は事前完了）  
**目標**：Unity Editorで小さなC# Componentを作り、Copilotの変更案をレビューし、実行・差分確認できる。

> 本資料は **v0.3.0タグのコードを変更するためのパッチではありません**。個人用Sceneと新規C#だけで演習します。公式Scene `OfficeOnlineFinalCandidate.unity` は変更しません。

**補助資料**：講義スライドの各ページで理解しきれなかった点は `docs/training/SLIDE_BY_SLIDE_DETAILED_GUIDE_v030.md` の同じ番号を参照してください。

## 0. 事前に準備するもの

- 必要ツールのインストール、GitHub Copilotのサインイン、プロジェクト起動までの手順は[Workshop参加者向けセットアップガイド](00_SETUP_GUIDE.md)を参照してください。
- Workshop当日までに、Windows PCでUnity Editor **6000.6.9f1**を起動し、指定リポジトリのPackage取得・Asset ImportとConsoleの確認を済ませます。
- オンライン接続デモを行う場合のみ、主催者の案内するUnity Cloud Project／Environmentとテストユーザーが必要です。Pythonは不要です。

**パスワード・トークン・招待コードを資料、Git、Copilotに貼り付けないでください。**

### 起動する

1. Gitで指定リポジトリをclone。`Assets/`、`Packages/`、`ProjectSettings/`があるフォルダーがプロジェクトのルート。
2. Unity Hub → **Projects → Add project from disk** からルートフォルダーを選択。
3. Unity 6000.6.9f1で開く。初回のPackage取得・Asset Importが終了してConsoleを確認。
4. 安定版を見学する場合のみ `Assets/VirtualOffice/Scenes/OfficeOnlineFinalCandidate.unity` をダブルクリックし、Playで動作を確認。**このSceneは編集・保存しない**。
5. C#演習に入る前にPlayを停止する。

## 1. Unity Editorの6つの窓を自分で探す

Editorのレイアウトは環境によって異なります。見つからないウィンドウは、Unity Editorの`Window`メニューから名前で開いてください。

| ウィンドウ | 何をするか | 手元での確認 |
|---|---|---|
| Hierarchy | Scene内のGameObjectを選ぶ | `Main Camera` やCubeがある |
| Scene | オブジェクトの配置を編集する | Cubeが表示される |
| Game | Cameraに映るプレイヤー画面 | Play後にCubeが回る |
| Inspector | TransformやComponentの設定を変える | `Rotation Speed` が見える |
| Project | Scene・C#・Prefabなどを探す | `Assets/VirtualOffice/...` を辿れる |
| Console | エラーやログを確認する | 赤エラーが0件 |

見つからなければUnity EditorのWindowメニューから該当ウィンドウを開きます。Consoleは `Window → General → Console` です。

### 確認①：SceneとGameを切り替える

- Sceneビュー：オブジェクトやCameraの場所を編集する側
- Gameビュー：Cameraを通して表示される実行結果を見る側
- Playボタンの実行中かどうかで、変更の保存・反映タイミングが異なります

## 2. C#の最小知識

```csharp
using UnityEngine;

public class WorkshopSpinner : MonoBehaviour
{
    [SerializeField] private float rotationSpeed = 30f;

    private void Update()
    {
        transform.Rotate(0f, rotationSpeed * Time.deltaTime, 0f);
    }
}
```

- `class`：データと処理をまとめる型。ファイル名は `WorkshopSpinner.cs` とし、クラス名 `WorkshopSpinner` に合わせる
- `MonoBehaviour`：GameObjectへComponentとして付けるスクリプトによく使う基底クラス
- `float`：小数型。`30f` の `f` はfloatの数値リテラルを示す
- `private`：他クラスからの直接アクセスを制限する修飾子
- `[SerializeField]`：privateなフィールドをUnityのInspectorで編集・シリアライズ可能にする
- `Update()`：通常、毎フレーム呼ばれるUnityイベントメソッド
- `transform.Rotate(...)`：Componentが付いているGameObjectを回転させる
- `Time.deltaTime`：前フレームからの経過秒。回転をフレーム数に依存しにくくする

**UnityではC#のソースを保存しただけでは、Scene内のGameObjectにComponentが付くとは限りません。** 取り付け操作も必要です。

## 3. 演習A：個人ブランチと演習用Sceneの作成

### A-1. ブランチを作る（PowerShell）

リポジトリのルートで、個人IDを使ったブランチを作ります。例：

```powershell
git status --short
git branch --show-current
git switch -c workshop/member01/unity-basic
```

`member01` は自分の識別子に変更。既存の未コミット変更があれば主催者に相談。ブランチ起点は主催者が指定する **資料更新済みの演習ベース** を用い、古い`v0.3.0`タグへ戻る必要はありません。

### A-2. 新規Sceneを作る

1. Unity Editorで正式Sceneが開いていたら**Playを停止**。
2. `File → New Scene` を選び、基本的な3D Scene（Basicなど）を新規作成。メニュー名はEditor構成により異なります。
3. Projectウィンドウの `Assets/VirtualOffice` 以下に `Workshop/Scenes` と `Workshop/Scripts` フォルダーを作ります。
4. `File → Save As...` で `Assets/VirtualOffice/Workshop/Scenes/Workshop_member01.unity` に保存。
5. Hierarchyに `Main Camera` とLightがあるか確認。なければ `GameObject` メニューから追加。
6. `GameObject → 3D Object → Cube` を追加し、名前を `ExerciseCube` に変更。Transformを Position `(0, 0, 0)`、Rotation `(0,0,0)`、Scale `(1,1,1)` にします。
7. GameビューでCubeが見えない場合はMain Cameraを選択し、位置や向きを調整します（例：Position `(0,1,-8)`、Rotation `(0,0,0)`）。
8. **Ctrl+SでSceneを保存**。正式Sceneを上書きしていないことをProjectで確認。

### 合格条件

- [ ] `Workshop_member01.unity` がProjectに存在
- [ ] Hierarchyに `ExerciseCube` がある
- [ ] InspectorでTransformを確認できる
- [ ] Play時にGameでCubeが表示される

## 4. 演習B：C# Componentを作成して動かす

### B-1. スクリプトを作る

`Assets/VirtualOffice/Workshop/Scripts/WorkshopSpinner.cs` を作成し、「2. C#の最小知識」にある`WorkshopSpinner`のコードを入力します。Unityがスクリプト名とクラス名を対応付けるため、ファイル名は正確に合わせてください。

Unityでコンパイルが完了したらConsoleの赤エラーが0件か確認します。赤エラーがある場合は次の手順へ進まず、エラーメッセージを確認します。

### B-2. Cubeへ追加する

1. Hierarchyで`ExerciseCube`を選択。
2. Inspectorで `Add Component` を押し、`WorkshopSpinner`を検索して追加（Projectからスクリプトをドラッグして追加しても構いません）。
3. Inspectorに **Rotation Speed** が現れたことを確認。`30` に設定。
4. `Play` を押す → CubeがY軸で回転するか確認。
5. `Play` を停止 → Rotation Speedを`90`にする → Play → 回転速度が変わるか確認。

### 合格条件

- [ ] Componentがアタッチされている
- [ ] Consoleが赤エラー0件
- [ ] Rotation Speedの数値がInspectorに表示される
- [ ] 30と90で回転速度の違いを確認できる

## 5. 演習C：Copilotと協力して停止スイッチを追加する

### C-1. まず説明だけを依頼

VS Codeで `WorkshopSpinner.cs` を開き、Copilot Chatを開きます。モードの表示はVS Code / Copilotの版で異なります。まず **質問・説明用途** で依頼します。

```text
UnityとC#の初心者です。現在開いているWorkshopSpinner.csの
MonoBehaviour、SerializeField、Update、Time.deltaTime、
transform.Rotateの意味を、具体例で説明してください。
コードは変更しないでください。根拠はこのファイルの実際の行に限定してください。
```

### C-2. 変更を依頼

```text
WorkshopSpinner.csに、Inspectorのチェックボックスで回転を
有効・無効にするbool rotateEnabledを追加してください。
[SerializeField] private bool rotateEnabled = true; を使い、
falseのときはUpdate内の回転処理を行わないようにしてください。
変更対象はWorkshopSpinner.csだけ。別ファイル、Unity設定、
Scene、Packagesは編集禁止です。
まず最小差分を提案し、変更内容とPlay確認手順を説明してください。
```

### C-3. 変更をレビューする

- Copilotが実際に編集した**ファイル数**を確認。対象は`WorkshopSpinner.cs`だけ
- `rotateEnabled`が1回だけ宣言されていること
- `if (!rotateEnabled)` の条件と return の意味を説明できること
- 既存の`rotationSpeed * Time.deltaTime`が残っていること
- **Accept / Keep前に差分を確認し、無関係な変更はUndo / Discard**すること

### C-4. Unityで検証する

1. Unity Editorへ戻り、Consoleが0エラーになるか確認。
2. Sceneの`ExerciseCube`を選び、Inspectorの`Rotate Enabled`をONにしてPlay → 回転。
3. Playを停止して`Rotate Enabled`をOFFにし、再度Play → 回転停止。
4. 再びPlay停止。Sceneとスクリプトを保存。
5. 実装できない場合は次の参考実装と比較します。別の`WorkshopSpinner.cs`を追加せず、演習用スクリプト1つだけを編集してください。

```csharp
using UnityEngine;

public class WorkshopSpinner : MonoBehaviour
{
    [SerializeField] private float rotationSpeed = 30f;
    [SerializeField] private bool rotateEnabled = true;

    private void Update()
    {
        if (!rotateEnabled) return;
        transform.Rotate(0f, rotationSpeed * Time.deltaTime, 0f);
    }
}
```

### 合格条件

- [ ] 回転ON/OFFを切り替えられた
- [ ] Copilotの変更案について意図と差分を説明できた
- [ ] 変更ファイルは演習用SceneとC#など必要なものだけ
- [ ] Unity Consoleの赤エラー0件

## 6. 発展演習（時間がある場合）

### D. UI ToolkitのUSSを読む・変更する

対象：`Assets/VirtualOffice/Final/UI/OfficeV037HudReadable.uss` の既存スタイル。

例：`.vo-hud-help { font-size: 13px; }` を小さく変更する。変更前に現行ファイル内のセレクタを確認し、`OfficeOnlineFinalCandidate.unity` の**個人複製**を使ってPlayで表示を確認する。C#やUXML、認証・通信コードへ変更を広げないこと。講師が許可した場合のみ実施。

### E. 植物を移動する

`OfficeOnlineFinalCandidate.unity` をUnityのProject上で複製し、個人のSceneとして開く。Hierarchyから植物（TallPlanterなど）を選び、InspectorのPosition X/Zを少し調整する。正式Sceneそのもの、Build ProfileのScene Listは変更しない。

## 7. Gitで差分を確認し、成果を共有する

PowerShellでリポジトリのルートから実行：

```powershell
git status --short
git diff --stat
git diff --check
```

新規ファイルは`git diff`だけでは内容が出ないので、`git status`で`??`（未追跡）も確認してください。対象が正しければステージング：

```powershell
git add -- Assets/VirtualOffice/Workshop/
git diff --cached --stat
git diff --cached --check
git commit -m "workshop: add and refine spinner component"
```

メンバー名・課題番号等のコミット規約は主催者の指示を優先してください。`Library/`、Windowsのexe、テスト用パスワードはGitへ含めません。

### 終了時の共有フォーマット

```text
編集したもの：Workshop_自分のID.unity / WorkshopSpinner.cs
変更内容：回転速度と回転ON/OFFをInspectorから変更できるようにした
Copilotの役割：コード説明・差分提案
人が確認したこと：Console 0エラー、回転ON/OFF、Git diff
残課題：あれば記載
```

## 8. エラーの切り分け表

| 症状 | 最初に確認するもの | 次の対応 |
|---|---|---|
| `Can't add script` | Consoleの最初の赤エラー | ファイル名・クラス名一致、public class、コンパイル |
| `CS0101`など重複定義 | 同名classが2ファイルないか | `.cs.txt`の正解例をAssetsにコピーしない |
| Cubeが見えない | Game / Camera / Position | Camera位置・向き・アクティブ状態を確認 |
| Cubeが回らない | Component有効化、値、Rotate Enabled | Rotation Speedが0でないか確認 |
| 変更がPlay停止後に戻る | Play中にInspectorを変えていないか | Play停止後に編集・保存する |
| UIやコードの色が変 | VS CodeのC#拡張 | Unityとの外部ツール連携設定を確認 |
| Agentが多数のファイルを編集 | CopilotのChangesとGit diff | 許可対象外の変更を採用しない |

## 9. 学習の完了判定

1. Scene、GameObject、Component、Prefabの違いを説明できる。
2. Cubeと`WorkshopSpinner`を自分で作成し、アタッチできる。
3. `Update()`、`SerializeField`、`Time.deltaTime`を説明できる。
4. Copilotの修正をdiffでレビューできる。
5. Unity PlayとConsoleで検証し、Gitで保存できる。

**この勉強会だけで複雑なオンラインC#を自由に変更できる水準になるわけではありません。** まずは小さなComponentで安全な編集・検証の流れを経験することが到達目標です。

## 参考資料

- Unity 6000.6 Editor：https://docs.unity.com/en-us/engine/6000.6/manual/unity-editor
- Hierarchy：https://docs.unity.com/en-us/engine/6000.6/manual/unity-editor/editor-windows-views-reference/hierarchy-window
- MonoBehaviour.Update：https://docs.unity.com/en-us/engine/6000.6/script-reference/unityengine/monobehaviour/update
- GitHub Copilot in VS Code：https://docs.github.com/en/copilot/how-tos/copilot-in-your-ide/chat-with-copilot/chat-in-ide?tool=vscode
