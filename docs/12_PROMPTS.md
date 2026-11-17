# 12. Copilotへの具体的な指示例（コピペ可能）

## Prompt 0：プロジェクト理解（変更禁止）

```text
このリポジトリはUnity 6.3 LTS / Universal 3Dの社内学習用バーチャルオフィスです。
.github/copilot-instructions.md を読み、
Assets/VirtualOffice/Editor/OfficeSceneBuilder.cs と
Assets/VirtualOffice/Scripts/OfficePlayerController.cs を比較してください。
各ファイルの役割、シーン生成のきっかけ、Unity Editorでの確認手順、
初心者が変更すると壊れやすい箇所を日本語で説明してください。
今回はファイルを変更しないでください。
```

## Prompt 1：机を2台追加（初回のコード変更）

```text
OfficeSceneBuilder.cs のみを変更し、既存の Desk A〜Desk D を維持したまま
Desk E と Desk F を追加して合計6台にしてください。
追加する座標の選定理由を説明し、会議エリア・通路との重なりを避けてください。
OfficePlayerController.cs、Package、ProjectSettingsは変更しないでください。
外部アセットや追加パッケージは使用しないでください。
修正前後の差分と、Unityでの「Console確認→Builder再実行→Play確認」の手順を提示してください。
BuilderはOfficeStarter.unityを上書きするので、そのリスクも明記してください。
```

## Prompt 2：受付カウンターを追加

```text
OfficeSceneBuilder.cs に受付カウンターを追加してください。
Unity標準のCubeを中心に構築し、移動経路を塞がず、既存家具を削除しないこと。
Hierarchy上で探しやすい親GameObjectと名前を付けてください。
どのコードを修正したか説明し、変更対象は原則このファイルだけとしてください。
再生成後に確認すべきことをチェックリストで示してください。
```

## Prompt 3：Materialの色変更方法を相談（実装前）

```text
M_Wall.mat と M_Blue.mat の色を変更したいです。
OfficeSceneBuilder.GetMaterial() は既存Materialを再利用する仕組みです。
今回の教材では、Inspectorから直接色を変える場合と、C#から再設定する場合の
メリット・注意点を説明してください。まだコードは修正しないでください。
```

## Prompt 4：差分レビュー

```text
今回のGit差分をレビューしてください。
次の観点で「問題なし／要修正／Unityでの確認が必要」を分類してください。
- Unity Editor専用APIがEditor外に漏れていないか
- 既存の4台のDesk、会議エリア、WASD操作が維持されるか
- Colliderの重なり、移動経路の閉塞がないか
- Scene、Material、Packageの意図しない上書きがないか
- 追加パッケージや外部通信が入っていないか
Unityで実機確認できていない項目は「未確認」と明記してください。
```

## Prompt 5：Consoleエラー対応

```text
Unity Consoleで以下のエラーが発生しました。
関係するC#ファイルを特定し、原因、修正候補、再発防止策を示してください。
変更は最小限にして、別ファイルやPackagesへの不要な変更は避けてください。
修正後、Unityで何を確認すればよいかも教えてください。

[Consoleからコピーした最初の赤エラーをここに貼る]
```

## Copilotへの依頼ルール

- **依頼は1つずつ**。家具追加、配色、カメラ操作を1回の依頼に混ぜない。
- 「何を変えないか」を具体的に伝える。
- 先に説明させてから変更させると、初心者が差分を理解しやすい。
- Diff→Unity Console→Playまでを人が確認する。
- 「動作確認済み」とAIが書いた場合、実際にUnityを操作したか確認する。
