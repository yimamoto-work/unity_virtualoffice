# 13. 準備・品質・ライセンスのチェックリスト

## A. 主催者の環境確認

- [ ] Unity Editorの正確なバージョンを記録した（`ProjectSettings/ProjectVersion.txt`）。
- [ ] Unity Editorの会社ライセンス条件と社内導入許可を確認した。
- [ ] VS Code Unity拡張 / C# / C# Dev Kitの起動を確認した。
- [ ] Copilotが社内ポリシーの範囲で使えることを確認した。
- [ ] Unity EditorからC#を開ける。
- [ ] Projectのルートに `.github/copilot-instructions.md` を配置した。

## B. Git配布品質

- [ ] `.gitignore` を配置し、`Library/ Temp/ Obj/ Logs/ UserSettings/` をコミットしていない。
- [ ] Scene/Material/C#と対応する `.meta` をコミットした。
- [ ] `Packages/` と `ProjectSettings/` を含めている。
- [ ] 初期コミット後、別フォルダーでcloneしてUnityを起動できる。
- [ ] 個人シーンを共有のベースラインに混入させていない。
- [ ] GitHubに置く場合は社内承認済みのPrivateリポジトリを利用している。

## C. 教材の受け入れ条件

- [ ] `Tools > Virtual Office > Build Starter Office` が実行できる。
- [ ] `OfficeStarter.unity` が開く。
- [ ] Console赤エラー0。
- [ ] 床、壁、4デスク、会議、ラウンジを確認できる。
- [ ] PlayでWASD移動・マウス視点変更・Esc解除できる。
- [ ] Builder再実行による上書き挙動を把握している。
- [ ] CopilotでDesk E/Fを作り、再生成後に6台確認できる。

## D. 会社利用／情報管理

- [ ] Unityライセンスの**適用プラン**と**利用人数**について担当部署またはUnityから確認を得た。
- [ ] トライアルを社内研修で使用できると勝手に判断していない。
- [ ] Unity Hub/Editorや拡張機能のインストールが承認されている。
- [ ] Copilotに顧客情報、機密ソース、個人情報、認証キーを入力しない。
- [ ] 外部アセットの利用ライセンスと配布可否を確認した（本教材は外部アセット不要）。
- [ ] 終了後の利用停止・アカウント処理も社内手順に従う。

> この資料はUnityライセンスへの法的な適格性を認定するものではありません。会社の財務規模が100万米ドルを超える前提で、非営利・短期間という理由だけでUnity Personalの利用資格が生じるわけではありません。社内担当部門またはUnityへの確認を行ってください。

## E. 参加者向け1枚メモ

- コード変更はPlayを止めてから。
- コード保存だけではシーンは変わらない。Builder再実行が必要。
- Builderの再実行は `OfficeStarter.unity` を上書きする。
- 自分のSceneは `Office_自分の識別子.unity` で保存。
- まずConsoleを見てからPlayする。
- `.meta` は消さない。`Library/` はGitに入れない。
- 動いたら小さくコミットする。
