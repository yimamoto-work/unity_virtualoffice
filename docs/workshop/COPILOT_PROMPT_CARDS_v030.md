# Copilot プロンプトカード（初学者のための4つの依頼）

## 1. 説明のみ（Ask）

```text
対象は現在開いているWorkshopSpinner.csだけです。
MonoBehaviour、SerializeField、Update、Time.deltaTime、transform.Rotateを
根拠行とともに説明してください。Unity初心者に分かるよう具体例を入れ、
コードや他ファイルを一切変更しないでください。
```

## 2. 最小変更案（Edit／Agent）

```text
WorkshopSpinner.csだけを編集してください。
目的：InspectorのチェックボックスでCubeの回転を停止できること。
方法：[SerializeField] private bool rotateEnabled = true; を追加し、
falseのときUpdateで回転しないようにする。
禁止：Scene、Prefab、Packages、他のC#、認証・通信コードは変更しない。
変更案を説明し、差分と確認手順を示してください。
```

## 3. 差分レビュー

```text
いまのGit差分のうちWorkshopSpinner.csをレビューしてください。
想定外のファイル変更、コンパイルエラー、誤った条件分岐、
不要な新しいAPI、Unityの実行上の懸念を指摘してください。
修正が必要でも、まず説明のみ返してください。
```

## 4. エラー調査

```text
Unity Consoleのエラーを貼ります。エラー文と対象ファイルに限定して、
発生原因の候補を優先順位付きで説明してください。
最小の修正を提案し、対象ファイル以外は変更しないでください。
パスワードやトークンは含んでいません。
```

## Copilotの誤答を見抜く4項目

- 既存ファイルにないメソッドやAPIを前提にしていないか
- 触ってはいけないファイルまで書き換えていないか
- 実際のUnity Editorとコードに基づく説明か
- 動作確認していないのに「成功した」と断定していないか
