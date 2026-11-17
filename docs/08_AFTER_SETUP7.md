# 08. セットアップ7以降：主催者の実践手順

前提：`OfficeStarter.unity` が生成済み、PlayでWASDとマウスによる移動確認済み、`Office_YourName.unity` に別名保存済み。

## Step 8. VS CodeとUnityを連携（10〜15分）

1. VS CodeにMicrosoftの **Unity** 拡張 `VisualStudioToolsForUnity.vstuc` をインストール（必要なC#関連拡張も確認）。
2. Unity Editor: `Window > Package Manager` を開き、`Visual Studio Editor` パッケージ `com.unity.ide.visualstudio` が **2.0.20以上**であることを確認。
3. Unity Editor: `Edit > Preferences > External Tools > External Script Editor`（Windows）からVS Codeを選択。
4. UnityのProjectで `Assets/VirtualOffice/Editor/OfficeSceneBuilder.cs` をダブルクリック。
5. VS Codeが開き、**Assets・Packages・ProjectSettingsが並ぶプロジェクトルート**をワークスペースとして扱っていることを確認。
6. VS CodeでGitHub Copilotが利用できることを確認。

**合格条件**：Unityから `.cs` をダブルクリックするとVS Codeで開き、Copilot Chatが応答する。

## Step 9. Unityの画面を見て理解（10分）

1. `Hierarchy` で `Virtual Office - edit objects here` を開く。
2. `01 - Work Desks`、`02 - Meeting Area`、`03 - Lounge and Plants`、`05 - Player (WASD + mouse)` を探す。
3. `Desk A` の `Top` を選択し、`Inspector > Transform` を観察。**この時点では変更しなくてよい**。
4. `Scene` と `Game` を切り替える。`Scene`は編集視点、`Game`はCameraが映す実行視点。
5. `Console` を開き、エラー0であることを再確認。

**合格条件**：どこが机の設定で、どこがカメラ／プレイヤーか説明できる。

## Step 10. Gitの復元ポイントを作る（5〜10分）

`07_GIT_WORKFLOW.md` を参照し、**初回コミットを先に作る**。すでにコミット済みならこのステップは省略。

## Step 11. Copilotにまず「読ませる」（5分）

VS CodeのGitHub Copilot Chatで次のように指示する。

```text
このUnityバーチャルオフィス教材を理解したいです。
最初に .github/copilot-instructions.md、
Assets/VirtualOffice/Editor/OfficeSceneBuilder.cs、
Assets/VirtualOffice/Scripts/OfficePlayerController.cs を読んでください。
2ファイルの役割、どの操作で3Dオフィスが生成されるか、
変更結果をUnityで確認する手順を、Unity初心者向けに説明してください。
今回はファイルを変更しないでください。
```

**合格条件**：CopilotがBuilderとPlayerControllerを区別して説明できる。実際のコードと違う説明は訂正する。

## Step 12. 演習①「机を4つから6つへ」（20〜30分）

> 最初の実装課題としておすすめ。SceneBuilderだけを編集するため、変更箇所が把握しやすい。

1. `git switch -c workshop/desk-addition` などで作業ブランチを作る（任意だが推奨）。
2. Unity Editorで**Playを停止**。
3. VS Codeで `OfficeSceneBuilder.cs` を開き、`12_PROMPTS.md` の「机の追加」をCopilotに依頼。
4. Copilotが提案した差分を見て、**既存4台を残し、2台追加するだけ**か確認。必要なら修正依頼。
5. VS Codeでコードを保存しUnityに戻る。スクリプトインポート／コンパイル終了を待つ。
6. Consoleの赤いエラーが0であることを確認。
7. **注意：現在の個人シーンを `File > Save` しておく**。Builderは`OfficeStarter.unity`を上書きする。
8. Unityメニュー `Tools > Virtual Office > Build Starter Office` を実行し、上書き確認を理解してから続行。
9. `Hierarchy > 01 - Work Desks` を開いて `Desk A`〜`Desk F` の6つを確認（追加時の命名に合わせる）。
10. Playで歩き、椅子や壁との衝突で通路が塞がれていないか確認。
11. Unityを停止してシーン保存。`git diff` →必要なC#とシーンをステージング→2回目コミット。

**合格条件**：6台あり、Consoleが正常で、移動できる。

**落とし穴**：単にC#コードを書き換えても、既存のシーンは変わらない。必ずBuilderを再実行する。

## Step 13. 演習②「オフィスの色を変える」（10〜15分）

最初は**コード変更を伴わないUnity操作**が理解しやすい。

1. `Project > Assets > VirtualOffice > Materials` を開く。
2. `M_Wall.mat` か `M_Blue.mat` を選択。
3. InspectorでMaterialの**Base Map/Base Color等の色指定**を変更（使用Shaderで名称が異なる）。
4. Scene/Gameで結果を確認。
5. 変更した `.mat` と必要なシーン変更だけをコミットする。

> `OfficeSceneBuilder.GetMaterial()` は既存のMaterialが存在するとそのまま返す。C#の初期色だけを書き換えてBuilder再実行しても、既存Materialの色は通常変わらない。初学者はInspector変更から始める。

## Step 14. 自由課題（15〜20分）

選択肢：受付カウンター、観葉植物の追加、会議用ホワイトボード、床面の配色変更。**外部アセット・ネットワークアクセス・新規パッケージは不要**。初回は1テーマだけ選ぶ。

## Step 15. 勉強会配布準備（15分）

1. 共通ベースのbranch/commitを確認。
2. 参加者がclone後に開くべきシーン名、操作方法、使用Unityパッチ番号をREADMEに記載。
3. 新しいPCのクリーンなフォルダーで `clone → Unity HubでAdd project from disk → Play` を検証。
4. 参加者が個人シーンを作る運用、Builderの上書き注意を説明。
5. ライセンス・情報システム部門の承認、Copilotへの入力制限を確認。

## エラー時の基本復旧

| 現象 | まず確認すること |
| --- | --- |
| C#を開いてもVS Codeが起動しない | External Script Editor、Unity拡張、Visual Studio Editorパッケージ |
| 赤いコンパイルエラー | Consoleの**最初の**エラーと変更差分 |
| コードを変更したのに机が増えない | Builderを再実行したか、違うシーンを表示していないか |
| 色が変わらない | 既存 `.mat` をInspectorで変更したか |
| 手動配置が消えた | BuilderがOfficeStarterを上書きした可能性。個人Scene、Git履歴を確認 |
| Playで動かない | Game画面にフォーカス、カーソル状態、Active Input Handling |
| Gitが重い | `Library/` をGitに追加していないか |

## 終了時の完成条件

- [ ] Unity → VS CodeでC#ファイルが開く
- [ ] Copilotにコードの役割を説明させた
- [ ] Copilotで1回以上C#を修正した
- [ ] UnityのConsoleで赤いエラー0
- [ ] オフィスを再生成し、机6台を確認した
- [ ] PlayでWASD移動ができる
- [ ] 改造結果をGitにコミットした
