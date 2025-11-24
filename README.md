
## 概要
* Bit Platform を試してみる

## Bit Platform

https://github.com/bitfoundation/bitplatform

※以下は AI 生成  

![alt text](docs/images/1763954262667.png)


C# (.NET) エコシステムにおける **Bit Platform** について調査・整理しました。

Bit Platform は、主に **Blazor (Web Assembly / Server)** や **.NET MAUI** を用いた Web・モバイル・デスクトップアプリケーション開発を加速させるための、包括的なフレームワークおよびボイラープレート（雛形）です。

以下に詳細をまとめました。

---

### 1. 設計思想 (Design Philosophy)

Bit Platform の根底にある思想は、**「車輪の再発明を防ぎ、開発のスタートダッシュを最速にする」**ことです。

* **Zero Configuration (設定不要):** プロジェクトの立ち上げ時に必要な、認証、権限管理、API通信、例外処理、CI/CDなどの「あって当たり前だが構築が面倒な機能」が最初から組み込まれています。
* **Clean Architecture (クリーンアーキテクチャ):** メンテナンス性とテスト容易性を高めるため、クリーンアーキテクチャや DDD (ドメイン駆動設計) の概念に基づいたプロジェクト構成が事前に定義されています。
* **One Language, Any Platform:** C# と .NET のみで、Web (SPA)、Android、iOS、Windows、macOS すべてに対応することを目指しています。
* **Developer Experience (DX) First:** 開発者がビジネスロジックの実装に集中できるよう、インフラ的なコード記述量を極限まで減らす設計になっています。

### 2. 主な機能 (Key Features)

Bit Platform は、大きく分けて「UIコンポーネントライブラリ」と「プロジェクトテンプレート（ボイラープレート）」の2つの要素で構成されています。

#### A. Bit Boilerplate (プロジェクトテンプレート)
これが Bit Platform の核心です。以下の機能が統合された状態でプロジェクトを開始できます。
* **マルチモード対応:** Blazor Server, Blazor WebAssembly, Hybrid (MAUI) を一つのソリューションで管理。
* **バックエンド機能:** ASP.NET Core Identity による認証・認可、OpenAPI (Swagger)、Entity Framework Core 設定済み。
* **オフライン対応:** プログレッシブ Web アプリ (PWA) のサポートと、オフラインデータベース同期。
* **多言語対応:** 多言語化 (i18n) の仕組みが実装済み。
* **DevOps:** GitHub Actions や Azure DevOps 用の CI/CD パイプラインが含まれています。

#### B. Bit.BlazorUI (UI コンポーネント)
50種類以上のネイティブ Blazor コンポーネントが含まれています。
* **主要コンポーネント:** DataGrid, Charts, Inputs, DatePicker, FileUpload など。
* **JS 依存の排除:** 可能な限り JavaScript を使わず、C# と CSS だけで動作するように設計されており、パフォーマンスが高いのが特徴です。
* **スタイリング:** 標準的なデザインシステムを採用し、カスタマイズも可能です。

### 3. 導入するメリット

企業やチームが Bit Platform を採用する主なメリットは以下の通りです。

* **開発工数の大幅な削減:**
    通常、数週間かかる「プロジェクトの基盤構築（認証、DB接続、共通エラー処理など）」が数分で終わります。
* **品質の標準化:**
    経験の浅いメンバーでも、最初からアーキテクチャが整っているため、コードの構造が崩れにくく、ベストプラクティスに沿った開発が可能です。
* **高いパフォーマンス:**
    Blazor のパフォーマンス・チューニング（AOTコンパイル設定やBrotli圧縮など）が最適化された状態で提供されます。
* **学習コストの低減:**
    フロントエンド（React/Vueなど）とバックエンド（C#）を行き来する必要がなく、C# だけでフルスタック開発が完結します。

### 4. ライセンス

Bit Platform はオープンソースプロジェクトであり、非常に寛容なライセンスを採用しています。

* **ライセンス形態:** **MIT License**
* **意味:** 商用利用、修正、配布が無料で行えます。著作権表示さえ残せば、企業のプロプライエタリな製品に組み込んでも問題ありません。

### 5. マネタイズ (ビジネスモデル)

「無料で提供して、どうやって運営しているのか？」という点は、導入時の持続可能性を判断する上で重要です。Bit Platform (開発元: Bit Space Development) のマネタイズモデルは以下のようです。

1.  **エンタープライズ・サポート / コンサルティング:**
    フレームワーク自体は無料ですが、導入支援、カスタム機能の開発、アーキテクチャのレビューなどの**技術コンサルティング**で収益を得ています。
2.  **受託開発:**
    Bit Platform を熟知したチームとして、クライアント企業のアプリケーション開発そのものを受託しています。
3.  **スポンサーシップ:**
    GitHub Sponsors などによる寄付を受け付けています。

> **注意:** Telerik や Syncfusion のような「有料のUIコンポーネント販売」は行っておらず、サービス（役務）による収益化がメインです。これにより、ベンダーロックインのリスクは比較的低いと言えます。

---

### まとめ

Bit Platform は、**「C# / .NET でモダンな Web・モバイルアプリを最速で作りたいが、アーキテクチャの設計に時間をかけたくない」** というケースに最適です。特に、業務アプリケーション（管理画面など）の構築において非常に強力な選択肢となります。

**次のステップのご提案:**
もしよろしければ、**「実際に Bit Boilerplate を使って、簡単な Hello World アプリを立ち上げるためのコマンド手順」** を作成しましょうか？ あるいは、**「MudBlazor など他の Blazor UI ライブラリとの比較」** について詳しく知りたいでしょうか？

## 詳細

### 環境
```sh
$ dotnet --version
10.0.100-rc.2.25502.107
```

### テンプレートのインストール
https://bitplatform.dev/templates/getting-started

```sh
dotnet new install Bit.Boilerplate::10.1.1
```

### プロジェクトの作成
https://bitplatform.dev/templates/create-project

```sh
dotnet new bit-bp --name MyFirstProject --pipeline None --sample true --cloudflare false
```

```sh
$ dotnet new bit-bp --name MyFirstProject --pipeline None --sample true --cloudflare false
The template "bit Boilerplate" was created successfully.

Processing post-creation actions...
Restoring /workspaces/dotnet10_bit_platform_study1/MyFirstProject/MyFirstProject.Web.slnf:
Restore succeeded.

The post action 84c0da21-51c8-4541-9940-6ca19af04ee6 is not supported.
Description: Opens README.md in the editor
```

### `dotnet new bit-bp` オプション一覧

| コマンド / オプション | 説明 | 型 / 選択肢 | デフォルト |
| :--- | :--- | :--- | :--- |
| **基本オプション** | | | |
| `-n`, `--name <name>` | 作成される出力の名前。指定がない場合は出力ディレクトリ名が使用されます。 | string | (ディレクトリ名) |
| `-o`, `--output <output>` | 生成された出力を配置する場所。 | string | - |
| `--dry-run` | テンプレート作成が行われた場合に実行される内容の概要を表示します（実際には作成しません）。 | bool | `False` |
| `--force` | 既存のファイルを変更する場合でも、コンテンツを強制的に生成します。 | bool | `False` |
| `--no-update-check` | テンプレートのインスタンス化時に、テンプレートパッケージの更新確認を無効にします。 | bool | `False` |
| `--project <project>` | コンテキスト評価に使用されるプロジェクト。 | string | - |
| `-lang`, `--language <C#>` | インスタンス化するテンプレート言語を指定します。 | string | `C#` |
| `--type <solution>` | インスタンス化するテンプレートタイプを指定します。 | string | - |
| **テンプレートオプション** | | | |
| `-he`, `--helpUrl <helpUrl>` | パラメータの詳細情報を取得するために以下のURLを開きます。 | string | `https://bitplatform.dev/templates/create-project` |
| `-da`, `--database`<br>`<MySql\|Other\|...>` | APIで使用するデータベース（EF Coreプロバイダー）を指定します。<br>※ `Other` を選択した場合、任意のプロバイダーを設定可能です。 | **choice**<br>・`SqlServer`<br>・`Sqlite`<br>・`PostgreSQL`<br>・`MySql` (MariaDB)<br>・`Other` | `Sqlite` |
| `-f`, `--filesStorage`<br>`<AzureBlobStorage\|Local\|...>` | APIで使用するファイルストレージ（Fluent Storage）を指定します。<br>※ `Other` を選択した場合、任意のプロバイダーを設定可能です。 | **choice**<br>・`Local` (App\_Data or Docker volume)<br>・`S3`<br>・`AzureBlobStorage`<br>・`Other` | `Local` |
| `-ap`, `--api`<br>`<Integrated\|Standalone>` | デプロイ構成を指定します。<br>・Integrated: APIとBlazor Serverを単一デプロイ<br>・Standalone: APIとBlazor Serverを分離 | **choice**<br>・`Integrated`<br>・`Standalone` | `Integrated` |
| `-p`, `--pipeline`<br>`<Azure\|GitHub\|None>` | CI/CDパイプラインを指定します。 | **choice**<br>・`GitHub` (Actions)<br>・`Azure` (DevOps)<br>・`None` | `GitHub` |
| `-m`, `--module`<br>`<Admin\|None\|Sales>` | 追加モジュールを指定します。 | **choice**<br>・`Admin` (Admin Panel)<br>・`Sales` (E-Commerce)<br>・`None` | `None` |
| `-c`, `--captcha`<br>`<None\|reCaptcha>` | キャプチャ（Google reCaptcha）の統合を指定します。 | **choice**<br>・`reCaptcha`<br>・`None` | `None` |
| `-as`, `--aspire` | .NET Aspire を追加します。 | bool | `true` |
| `-no`, `--notification` | プッシュ通知機能を追加します。 | bool | `true` |
| `-s`, `--sample` | Todoページのサンプルを追加します。 | bool | `false` |
| `-se`, `--sentry` | Sentry（エラートラッキング）を追加します。 | bool | `false` |
| `-p:a`, `--appInsights` | Application Insightsを追加します。 | bool | `false` |
| `-si`, `--signalR` | SignalRのサンプルを追加します。 | bool | `false` |
| `-of`, `--offlineDb` | クライアントサイドでのEF Core DbContext（オフラインデータストレージ）サポートを追加します。<br>※オフライン機能が不要な場合は非推奨です。 | bool | `false` |
| `-cl`, `--cloudflare` | Cloudflare CDN 統合を追加します。 | bool | `true` |
| `-ad`, `--ads` | Google Ads 統合を追加します。 | bool | `false` |
| `-p:ap`, `--apiServerUrl`<br>`<apiServerUrl>` | バックエンドAPIサーバーのURL。後で変更可能です。 | string | `use-your-api-server-url-here.com` |
| `-w`, `--webAppUrl`<br>`<webAppUrl>` | WebアプリのURL。後で変更可能です。 | string | `use-your-web-app-url-here.com` |


## 実行

nodejs が無いとエラーになるのでインストール
```
curl -o- https://raw.githubusercontent.com/nvm-sh/nvm/master/install.sh | bash
source ~/.bashrc
nvm --version
nvm install v24
node --version
```

```
dotnet run --project MyFirstProject/src/Server/MyFirstProject.Server.Web
```

http://localhost:5000  
※自動でポートフォワーディングされなかったので手動で追加  

Email: `test@bitplatform.dev`  
PW: `123456`


なんか崩れてる？  
![alt text](docs/images/1763953671966.png)

![alt text](docs/images/1763953699526.png)

変なところに表示されてる  
![alt text](docs/images/1763953969106.png)

見た目は変だけど機能はしてるっぽい  
![alt text](docs/images/1763954084112.png)