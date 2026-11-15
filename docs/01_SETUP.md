# 01. 参加者向けセットアップ手順

**勉強会前日までに完了させてください。** ダウンロード量が大きく、当日全員でのインストールは進行リスクになります。

## 0. 最初に確認

- [ ] Unityをインストールできる社内PCである（IT管理者の許可、ストレージ空き、ネットワーク制限を確認）。
- [ ] Unityの適切なライセンスが利用できる（会社主催の場合、社内管理者に確認）。
- [ ] VS Codeが使える。
- [ ] GitHub CopilotをVS Codeで利用できる（会社のポリシーに従う）。
- [ ] Unity EditorをGUIで実行できる。**WSL2内部ではなくWindows側のローカルフォルダー**にUnityプロジェクトを置くのがおすすめ。

## 1. Unity Hubをインストール

1. `https://unity.com/download` を開く。
2. Unity Hubをダウンロードしてインストール。
3. Unityアカウントにサインインする。組織で利用する場合は社内が指定したアカウント／ライセンスを使用。
4. Hubのライセンス画面で利用可能状態を確認。

## 2. Unity Editorをインストール

1. Hubの **Installs → Install Editor** を選ぶ。
2. **Unity 6.3 LTS** のうち、主催者から指定された**完全一致のバージョン（パッチを含む）**を選ぶ。Hubに見つからなければUnity Download Archiveを使用。
3. 初回はWindows/Macデスクトップでエディターを動かせれば十分。Android、iOS、WebGLのビルドモジュールは不要。
4. インストール後、HubでUnity Editorのバージョンを確認。

## 3. 初回用Unityプロジェクトを作る（主催者）

1. Hub → **Projects → New project**。
2. テンプレート **Universal 3D** を選ぶ（Universal Render Pipeline / URPを使用）。
3. プロジェクト名 `VirtualOfficeWorkshop`、保存先はローカルディスクの専用フォルダー。
4. 作成する。Editorが起動し、シーンビューが表示されるまで待つ。
5. Unity Editorを閉じる。
6. スターターZIPを展開し、**ZIP内の `Assets` と `.github` を、プロジェクト直下にフォルダーを統合してコピー**する。`Assets` をフォルダーごと置き換えない。
7. Unity Editorを再度開く。Consoleの赤いコンパイルエラーがないことを確認。
8. **Tools → Virtual Office → Build Starter Office** を実行する。
9. 上部の ▶ Play を押す。Gameウィンドウをクリックして、WASDとマウスで移動できればOK。
10. Playを止め、**File → Save As...** で個人のシーンを保存する。必要に応じてGitに初回コミットする。

> 参加者に主催者が完成させたGitリポジトリを配る場合は、手順3の新規プロジェクト作成やZIPコピーは不要です。cloneしたプロジェクトをHubの「Add project from disk」で開きます。

## 4. VS Code連携

1. VS Codeの拡張機能からMicrosoft製 **Unity** 拡張機能（`VisualStudioToolsForUnity.vstuc`）を追加。依存する **C#** と **C# Dev Kit** も導入する。
2. Unityで **Window → Package Manager** を開き、**Visual Studio Editor** パッケージ（`com.unity.ide.visualstudio`）がインストール済みで**2.0.20以上**であることを確認する。
3. Unityで **Edit → Preferences → External Tools**（macOSではUnityメニューのPreferences/Settings）を開く。
4. External Script Editorに **Visual Studio Code** を指定する。
5. Projectウィンドウで `OfficePlayerController.cs` をダブルクリックし、VS Codeで開くことを確認。
6. VS Codeで**Unityプロジェクトのルートフォルダー**を開く（`Assets` サブフォルダーだけを開かない）。
7. VS CodeでGitHub Copilotを使えることを確認。`.github/copilot-instructions.md` を参照させる。

**注意：** 旧 `Visual Studio Code Editor` Unityパッケージ（`com.unity.ide.vscode`）はサポート終了。インストールしない。

## 5. Game画面の操作

| 操作 | キー |
| --- | --- |
| 前後左右 | W / A / S / D または方向キー |
| 視点変更 | マウス |
| 速く歩く | Shift |
| カーソル解放 | Esc |
| 視点操作に戻る | Game画面内で左クリック |
| Unity編集画面へ | ▶ Playボタンを再度クリックして停止 |

入力システムは新/旧両方への対応を考慮した実装です。動かない場合は `docs/05_TROUBLESHOOTING.md` を参照してください。

## 6. インストール完了条件

- [ ] Unity 6.3 LTS の指定パッチでプロジェクトが開く。
- [ ] Consoleに赤いエラーが出ていない。
- [ ] 床、壁、4デスク、会議エリア、ソファ、観葉植物が見える。
- [ ] WASDで移動、マウスで視点が変わる。
- [ ] `OfficeSceneBuilder.cs` がVS Codeで開く。
- [ ] Copilotでコードに関する回答ができる。

## 公式リンク

- Hub：https://learn.unity.com/tutorial/explore-the-unity-hub?version=6.3
- Universal 3D：https://docs.unity3d.com/ja/current/Manual/urp/creating-a-new-project-with-urp.html
- Unity × VS Code：https://code.visualstudio.com/docs/other/unity
