using Tenable.Api.WebAppScanning.Models;

namespace Tenable.Api.Test.WebAppScanning;

/// <summary>A scan settings object with every property set, as JSON (in the order the model writes it) and as a model.</summary>
internal static class WasSettingsTestData
{
	public const string SettingsJson = """{"description":"Weekly","timeout":"02:00:00","queue_timeout":"12:00:00","debug_mode":false,"input_force":true,"debug_config":{"trace":true},"remediation":false,"token_type":"cookie","token_name":"session","credentials":{"credential_ids":["c1"]},"scope":{"option":"urls","urls":["https://www.example.com/app"],"exclude_file_extensions":["js"],"exclude_path_patterns":["logout"],"dom_depth_limit":5,"directory_depth_limit":10,"page_limit":10000,"auto_redundant_paths":3,"decompose_paths":true,"exclude_binaries":true,"deduplicate_pages":false,"crawl_script":{"name":"login"},"crawl_script_filename":"login.side","openapi_file":"e30=","openapi_filename":"api.json","openapi_file_url":"https://www.example.com/openapi.json","graphql_file":"dHlwZQ==","graphql_filename":"schema.graphql","graphql_file_url":"https://www.example.com/schema.graphql","graphql_introspection":true,"soap_file":"PHg=","soap_filename":"service.wsdl","soap_file_url":"https://www.example.com/service.wsdl"},"plugin":{"mode":"enable","ids":[98000],"names":["SQL Injection"],"families":["Injection"],"rate_limiter":{"requests_per_second":25,"autothrottle":true,"timeout_threshold":100}},"browser":{"screen_width":1600,"screen_height":1200,"ignore_images":true,"job_timeout":60000,"analysis":true,"pool_size":2},"http":{"response_max_size":5000000,"request_redirect_limit":2,"user_agent":"WAS","custom_user_agent":true,"request_headers":{"Accept":"*/*"},"request_concurrency":10,"request_timeout":5000,"include_scan_id":true},"chrome":{"finish_wait":1,"page_load_wait":2,"command_wait":3,"script_finish_wait":4,"script_page_load_wait":5,"script_command_wait":6,"disable_web_security":true},"chrome_script":{"finish_wait":7},"assessment":{"enable":true,"rfi_remote_url":"https://www.example.com/rfi.txt","dictionary":"limited","fingerprinting":true,"bruteforce":false,"file_upload":false,"secret_validation":true,"element_exclusions":[{"element_type":"dom_element","selector_type":"text","selector":"Logout"}]},"audit":{"forms":true,"cookies":true,"ui_forms":true,"ui_inputs":false,"headers":true,"links":true,"parameter_names":false,"parameter_values":true,"jsons":true,"xmls":true,"cookies_extensively":false,"with_raw_payloads":false,"with_both_http_methods":true,"with_extra_parameter":false,"path_parameters":true,"paths":true,"include_vector_patterns":["form"]},"session":{"token_type":"header","token_name":"Authorization"}}""";

	public static WasScanSettings Settings() => new()
	{
		Description = "Weekly",
		Timeout = "02:00:00",
		QueueTimeout = "12:00:00",
		DebugMode = false,
		InputForce = true,
		DebugConfig = Element("""{"trace":true}"""),
		Remediation = Element("false"),
		TokenType = "cookie",
		TokenName = "session",
		Credentials = new WasCredentialSettings { CredentialIds = ["c1"] },
		Scope = Scope(),
		Plugin = new WasPluginSettings
		{
			Mode = "enable",
			Ids = [98000],
			Names = ["SQL Injection"],
			Families = ["Injection"],
			RateLimiter = new WasRateLimiter { RequestsPerSecond = 25, AutoThrottle = true, TimeoutThreshold = 100 }
		},
		Browser = new WasBrowserSettings { ScreenWidth = 1600, ScreenHeight = 1200, IgnoreImages = true, JobTimeout = 60000, Analysis = true, PoolSize = 2 },
		Http = new WasHttpSettings
		{
			ResponseMaxSize = 5000000,
			RequestRedirectLimit = 2,
			UserAgent = "WAS",
			CustomUserAgent = true,
			RequestHeaders = new Dictionary<string, string> { ["Accept"] = "*/*" },
			RequestConcurrency = 10,
			RequestTimeout = 5000,
			IncludeScanId = true
		},
		Chrome = new WasChromeSettings { FinishWait = 1, PageLoadWait = 2, CommandWait = 3, ScriptFinishWait = 4, ScriptPageLoadWait = 5, ScriptCommandWait = 6, DisableWebSecurity = true },
		ChromeScript = new WasChromeSettings { FinishWait = 7 },
		Assessment = new WasAssessmentSettings
		{
			Enable = true,
			RfiRemoteUrl = "https://www.example.com/rfi.txt",
			Dictionary = "limited",
			Fingerprinting = true,
			BruteForce = false,
			FileUpload = false,
			SecretValidation = true,
			ElementExclusions = [new WasElementExclusion { ElementType = "dom_element", SelectorType = "text", Selector = Element("\"Logout\"") }]
		},
		Audit = Audit(),
		Session = new WasSessionSettings { TokenType = "header", TokenName = "Authorization" }
	};

	private static WasScopeSettings Scope() => new()
	{
		Option = "urls",
		Urls = ["https://www.example.com/app"],
		ExcludeFileExtensions = ["js"],
		ExcludePathPatterns = ["logout"],
		DomDepthLimit = 5,
		DirectoryDepthLimit = 10,
		PageLimit = 10000,
		AutoRedundantPaths = 3,
		DecomposePaths = true,
		ExcludeBinaries = true,
		DeduplicatePages = false,
		CrawlScript = Element("""{"name":"login"}"""),
		CrawlScriptFileName = "login.side",
		OpenApiFile = "e30=",
		OpenApiFileName = "api.json",
		OpenApiFileUrl = "https://www.example.com/openapi.json",
		GraphQLFile = "dHlwZQ==",
		GraphQLFileName = "schema.graphql",
		GraphQLFileUrl = "https://www.example.com/schema.graphql",
		GraphQLIntrospection = true,
		SoapFile = "PHg=",
		SoapFileName = "service.wsdl",
		SoapFileUrl = "https://www.example.com/service.wsdl"
	};

	private static WasAuditSettings Audit() => new()
	{
		Forms = true,
		Cookies = true,
		UiForms = true,
		UiInputs = false,
		Headers = true,
		Links = true,
		ParameterNames = false,
		ParameterValues = true,
		Jsons = true,
		Xmls = true,
		CookiesExtensively = false,
		WithRawPayloads = false,
		WithBothHttpMethods = true,
		WithExtraParameter = false,
		PathParameters = true,
		Paths = true,
		IncludeVectorPatterns = ["form"]
	};

	public static System.Text.Json.JsonElement Element(string json) => System.Text.Json.JsonSerializer.Deserialize<System.Text.Json.JsonElement>(json);

	/// <summary>Asserts that settings read from <see cref="SettingsJson"/> hold every value, comparing JSON values by their text.</summary>
	public static void ShouldMatchSettingsTestData(this WasScanSettings? settings)
	{
		settings.Should().BeEquivalentTo(Settings(), WasTestData.WithoutJsonElements);
		settings!.DebugConfig!.Value.GetRawText().Should().Be("""{"trace":true}""");
		settings.Remediation!.Value.GetRawText().Should().Be("false");
		settings.Scope!.CrawlScript!.Value.GetRawText().Should().Be("""{"name":"login"}""");
		settings.Assessment!.ElementExclusions![0].Selector!.Value.GetString().Should().Be("Logout");
	}
}
