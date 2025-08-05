### Step 1 検証 ― A から Z までの 26 手順

| Letter | やること                                    | 要点                                                                                                                                                      |
| :----: | ------------------------------------------- | --------------------------------------------------------------------------------------------------------------------------------------------------------- |
| **A**  | **前提環境を確認**                          | Azure サブスクリプション、`az` CLI、.NET 8 SDK、VS Code をローカルに用意。                                                                                |
| **B**  | **CLI と拡張をインストール**                | `az extension add --name api-management`; <br>`npm i -g mcptools`; <br>VS Code 拡張「MCP Inspector」を追加。([GitHub][1], [Visual Studio Marketplace][2]) |
| **C**  | **Azure にログイン**                        | `az login` → テナント `7237b209-b62e-4010-ab1d-5f9db270582c` を選択。                                                                                     |
| **D**  | **リソース グループ作成**                   | `az group create -n rg-mcp-poc -l japaneast`                                                                                                              |
| **E**  | **Function App 用のインフラ**               | `az storage account create …` → `az functionapp plan create --plan func-plan … --sku Y1`                                                                  |
| **F**  | **Functions プロジェクトをスキャフォルド**  | `bash<br>func init McpDemo --worker-runtime dotnet<br>cd McpDemo && func new --template "HTTP trigger" --name GetItems<br>`                               |
| **G**  | **`GetItems` を改造**                       | `GetItems` にモック JSON を返すロジックを追加（`[{"id":1,"name":"foo"}]` など）。                                                                         |
| **H**  | **PRM エンドポイントを実装**                | 新ファイル `Prm.cs` を追加し、`/​.well-known/oauth-protected-resource` で PRM JSON を返す。                                                               |
| **I**  | **`builder.Services.AddMcp()` を追加**      | `Program.cs` で **MCP 拡張**を読み込み、PRM の自動生成を有効化。([TECHCOMMUNITY.MICROSOFT.COM][3])                                                        |
| **J**  | **ローカルで動作確認**                      | `func start` → `curl http://localhost:7071/.well-known/oauth-protected-resource` で PRM が返るかチェック。                                                |
| **K**  | **Azure にデプロイ**                        | `func azure functionapp publish mcp-demo-func`                                                                                                            |
| **L**  | **API アプリ登録（リソース）**              | Entra ID で `mcp-demo-api` を登録 → `api://mcp-server` を **App ID URI** に設定し、スコープ `MCP.Access` を公開。                                         |
| **M**  | **クライアント アプリ登録**                 | `mcp-demo-client` を作成 → リダイレクト URI に `http://localhost`; API の許可に `MCP.Access` を追加し、ユーザー同意。                                     |
| **N**  | **APIM の AI Gateway チャネルを有効化**     | サービス設定で **“AI Gateway Early (GenAI)”** に変更。([Microsoft Learn][4])                                                                              |
| **O**  | **APIM で Functions を MCP API として公開** | ポータル → **MCP Servers > + Create → Expose API as MCP server** で Function を選択。([Microsoft Learn][5])                                               |
| **P**  | **`validate-jwt` ポリシーを追加**           | `aud`= `api://mcp-server`, `scp` = `MCP.Access` を要求。                                                                                                  |
| **Q**  | **401 時に PRM の場所を示すヘッダーを付与** | `WWW-Authenticate: Bearer resource_metadata="https://<apim>/​.well-known/oauth-protected-resource"` を `choose` ポリシーで設定。                          |
| **R**  | **注意: Body を触らない**                   | ポリシーで `context.Response.Body` を参照するとストリームが壊れるので禁止。([Microsoft Learn][5])                                                         |
| **S**  | **PRM 取得テスト**                          | `curl https://<apim>/.well-known/oauth-protected-resource` → JSON が返ることを確認。                                                                      |
| **T**  | **トークン無しで 401 を確認**               | `curl https://<apim>/items` → `401` + `resource_metadata` が付与されること。                                                                              |
| **U**  | **アクセストークンを取得**                  | `bash<br>az account get-access-token \ <br>  --resource api://mcp-server \ <br>  -o tsv --query accessToken > token.txt`                                  |
| **V**  | **mcptools で呼び出し**                     | `mcp call https://<apim>/items --token $(cat token.txt)` → モック JSON が返ることを確認。                                                                 |
| **W**  | **MCP Inspector で GUI デバッグ**           | VS Code → _MCP Inspector_ → サーバを登録 → `items` を実行し、ログ／SSE を確認。([Visual Studio Marketplace][2])                                           |
| **X**  | **Copilot Chat 連携の事前準備**             | `.vscode/mcp.json` に APIM エンドポイントを追加しておく（Step 2 で流用）。([Visual Studio Code][6])                                                       |
| **Y**  | **受け入れ基準をチェック**                  | 1) PRM 取得可、2) 401 に `resource_metadata`、3) トークンで 200 ── 全て通れば Step 1 合格。                                                               |
| **Z**  | **結果をドキュメント化**                    | 手順・設定値・スクリーンショットを `POC-Step1.md` にまとめ、GitHub にプッシュして完了。                                                                   |

---

これで **Step 1 の検証**は “A から Z” まで一気通貫で実行できます。途中で詰まった工程があれば、その文字を教えていただければピンポイントでサポートします！

[1]: https://github.com/f/mcptools?utm_source=chatgpt.com "f/mcptools: A command-line interface for interacting with ..."
[2]: https://marketplace.visualstudio.com/items?itemName=DhananjaySenday.mcp--inspector&utm_source=chatgpt.com "MCP Inspector"
[3]: https://techcommunity.microsoft.com/blog/integrationsonazureblog/expose-rest-apis-as-mcp-servers-with-azure-api-management-and-api-center-now-in-/4415013?utm_source=chatgpt.com "Expose REST APIs as MCP servers with Azure ..."
[4]: https://learn.microsoft.com/en-us/azure/api-management/configure-service-update-settings?utm_source=chatgpt.com "Configure API Management settings for service updates"
[5]: https://learn.microsoft.com/en-us/azure/api-management/export-rest-mcp-server?utm_source=chatgpt.com "Expose REST API in API Management as MCP server"
[6]: https://code.visualstudio.com/docs/copilot/chat/mcp-servers?utm_source=chatgpt.com "Use MCP servers in VS Code"
