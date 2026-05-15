using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Net;
using System.Net.Http;
using System.Net.Sockets;
using System.Threading.Tasks;
using System.Text.Json;
using HtmlAgilityPack;

class OSINTTool
{
    private static readonly HttpClient client = new HttpClient();

    static async Task Main(string[] args)
    {
        while (true)
        {
            Console.WriteLine("OSINT Tool");
            Console.WriteLine("Choose search type:");
            Console.WriteLine("1. Username");
            Console.WriteLine("2. IP Address");
            Console.WriteLine("3. Website / Domain");
            Console.WriteLine("4. Email address");
            Console.WriteLine("5. Exit");
            string? choice = Console.ReadLine();

            if (choice == "1")
            {
                Console.WriteLine("Enter username:");
                string? username = Console.ReadLine();
                if (string.IsNullOrEmpty(username))
                {
                    Console.WriteLine("Invalid input.");
                    continue;
                }
                await CheckUsernameProfiles(username);

                Console.WriteLine("For Discord, enter user ID (not username, as usernames are not unique):");
                string? discordId = Console.ReadLine();
                if (!string.IsNullOrEmpty(discordId))
                {
                    Console.WriteLine("Enter Discord bot token (optional, leave blank if none):");
                    string? token = Console.ReadLine();
                    await CheckDiscord(discordId, token);
                }
            }
            else if (choice == "2")
            {
                Console.WriteLine("Enter IP address:");
                string? ip = Console.ReadLine();
                if (string.IsNullOrEmpty(ip))
                {
                    Console.WriteLine("Invalid input.");
                    continue;
                }
                await GetIPInfo(ip);
            }
            else if (choice == "3")
            {
                Console.WriteLine("Enter website or domain:");
                string? domain = Console.ReadLine();
                if (string.IsNullOrEmpty(domain))
                {
                    Console.WriteLine("Invalid input.");
                    continue;
                }
                await CheckDomain(domain);
            }
            else if (choice == "4")
            {
                Console.WriteLine("Enter email address:");
                string? email = Console.ReadLine();
                if (string.IsNullOrEmpty(email))
                {
                    Console.WriteLine("Invalid input.");
                    continue;
                }
                await CheckEmailAddress(email);
            }
            else if (choice == "5")
            {
                Console.WriteLine("Exiting...");
                break;
            }
            else
            {
                Console.WriteLine("Invalid choice.");
            }

            Console.WriteLine("\nPress Enter to continue...");
            Console.ReadLine();
            Console.Clear();
        }
    }

    static async Task CheckGitHub(string username)
    {
        try
        {
            string url = $"https://api.github.com/users/{username}";
            var request = new HttpRequestMessage(HttpMethod.Get, url);
            request.Headers.Add("User-Agent", "OSINT-Tool");
            HttpResponseMessage response = await client.SendAsync(request);
            if (response.IsSuccessStatusCode)
            {
                string json = await response.Content.ReadAsStringAsync();
                var user = JsonSerializer.Deserialize<GitHubUser>(json);
                if (user != null)
                {
                    Console.WriteLine($"GitHub: User found - {user.name ?? "N/A"} ({user.login ?? username})");
                    Console.WriteLine($"Bio: {user.bio ?? "N/A"}");
                    Console.WriteLine($"Followers: {user.followers}, Following: {user.following}");
                    Console.WriteLine($"Public repos: {user.public_repos}");
                    Console.WriteLine($"Location: {user.location ?? "N/A"}");
                }
                else
                {
                    Console.WriteLine("GitHub: Failed to parse user data.");
                }
            }
            else if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
            {
                Console.WriteLine("GitHub: User not found.");
            }
            else
            {
                Console.WriteLine($"GitHub: Error - {response.StatusCode}");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"GitHub: Exception - {ex.Message}");
        }
    }

    static async Task CheckTikTok(string username)
    {
        try
        {
            string url = $"https://www.tiktok.com/@{username}";
            var request = new HttpRequestMessage(HttpMethod.Get, url);
            request.Headers.Add("User-Agent", "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/91.0.4472.124 Safari/537.36");
            HttpResponseMessage response = await client.SendAsync(request);
            if (response.IsSuccessStatusCode)
            {
                string html = await response.Content.ReadAsStringAsync();
                var doc = new HtmlDocument();
                doc.LoadHtml(html);

                // Try to extract from __NEXT_DATA__ script
                var scriptNode = doc.DocumentNode.SelectSingleNode("//script[@id='__NEXT_DATA__']");
                if (scriptNode != null)
                {
                    string json = scriptNode.InnerText;
                    try
                    {
                        var data = JsonSerializer.Deserialize<JsonElement>(json);
                        var user = data.GetProperty("props").GetProperty("pageProps").GetProperty("userInfo").GetProperty("user");
                        string nickname = user.GetProperty("nickname").GetString() ?? "N/A";
                        string bio = user.GetProperty("signature").GetString() ?? "N/A";
                        int followers = user.GetProperty("followerCount").GetInt32();
                        int following = user.GetProperty("followingCount").GetInt32();
                        int likes = user.GetProperty("heartCount").GetInt32();
                        int videos = user.GetProperty("videoCount").GetInt32();

                        Console.WriteLine($"TikTok: User @{username} exists.");
                        Console.WriteLine($"Nickname: {nickname}");
                        Console.WriteLine($"Bio: {bio}");
                        Console.WriteLine($"Followers: {followers}");
                        Console.WriteLine($"Following: {following}");
                        Console.WriteLine($"Likes: {likes}");
                        Console.WriteLine($"Videos: {videos}");
                    }
                    catch
                    {
                        // Fallback to meta
                        var titleNode = doc.DocumentNode.SelectSingleNode("//title");
                        string title = titleNode?.InnerText ?? "N/A";
                        var descNode = doc.DocumentNode.SelectSingleNode("//meta[@name='description']");
                        string desc = descNode?.GetAttributeValue("content", "N/A") ?? "N/A";
                        Console.WriteLine($"TikTok: User @{username} exists.");
                        Console.WriteLine($"Title: {title}");
                        Console.WriteLine($"Description: {desc}");
                    }
                }
                else
                {
                    Console.WriteLine($"TikTok: User @{username} exists, but unable to parse details.");
                }
            }
            else if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
            {
                Console.WriteLine($"TikTok: User @{username} not found.");
            }
            else
            {
                Console.WriteLine($"TikTok: Error - {response.StatusCode}");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"TikTok: Exception - {ex.Message}");
        }
    }

    static async Task CheckTwitter(string username)
    {
        // Twitter API v2 requires Bearer token, this is a placeholder
        Console.WriteLine("Twitter: API requires authentication and is not implemented in this tool.");
        Console.WriteLine("Try GitHub, TikTok, Instagram, Reddit, Telegram, Pastebin, or Discord for public username checks.");
    }

    static async Task CheckUsernameProfiles(string username)
    {
        Console.WriteLine("\n--- Username scan across services ---");
        await CheckGitHub(username);
        await CheckTikTok(username);
        await CheckInstagram(username);
        await CheckReddit(username);
        await CheckTelegram(username);
        await CheckPastebin(username);
        Console.WriteLine("--- End username scan ---\n");
    }

    static async Task CheckTelegram(string username)
    {
        try
        {
            string url = $"https://t.me/{username}";
            var request = new HttpRequestMessage(HttpMethod.Get, url);
            request.Headers.Add("User-Agent", "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/91.0.4472.124 Safari/537.36");
            HttpResponseMessage response = await client.SendAsync(request);
            if (response.IsSuccessStatusCode)
            {
                Console.WriteLine($"Telegram: User @{username} exists.");
            }
            else if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
            {
                Console.WriteLine($"Telegram: User @{username} not found.");
            }
            else
            {
                Console.WriteLine($"Telegram: Error - {response.StatusCode}");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Telegram: Exception - {ex.Message}");
        }
    }

    static async Task CheckPastebin(string username)
    {
        try
        {
            string url = $"https://pastebin.com/u/{username}";
            var request = new HttpRequestMessage(HttpMethod.Get, url);
            request.Headers.Add("User-Agent", "OSINT-Tool/1.0");
            HttpResponseMessage response = await client.SendAsync(request);
            if (response.IsSuccessStatusCode)
            {
                Console.WriteLine($"Pastebin: User {username} profile exists.");
            }
            else if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
            {
                Console.WriteLine($"Pastebin: User {username} not found.");
            }
            else
            {
                Console.WriteLine($"Pastebin: Error - {response.StatusCode}");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Pastebin: Exception - {ex.Message}");
        }
    }

    static async Task CheckEmailAddress(string email)
    {
        if (string.IsNullOrWhiteSpace(email) || !email.Contains('@'))
        {
            Console.WriteLine("Email: Invalid email address.");
            return;
        }

        string[] parts = email.Split('@', 2);
        if (parts.Length != 2 || string.IsNullOrWhiteSpace(parts[0]) || string.IsNullOrWhiteSpace(parts[1]))
        {
            Console.WriteLine("Email: Invalid email address.");
            return;
        }

        string domain = parts[1].Trim();
        Console.WriteLine($"Email: {email}");
        Console.WriteLine($"Email domain: {domain}");
        await CheckDNSRecords(domain);
        await PerformWhois(domain);
    }

    static async Task CheckDNSRecords(string host)
    {
        try
        {
            var addresses = await Dns.GetHostAddressesAsync(host);
            Console.WriteLine($"DNS: {addresses.Length} address record(s) found for {host}");
            foreach (var address in addresses)
            {
                Console.WriteLine($" - {address}");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"DNS: Exception resolving {host} - {ex.Message}");
        }

        await QueryDnsRecord(host, "MX");
        await QueryDnsRecord(host, "NS");
        await QueryDnsRecord(host, "TXT");
    }

    static async Task QueryDnsRecord(string host, string recordType)
    {
        try
        {
            var info = new ProcessStartInfo
            {
                FileName = "nslookup",
                Arguments = $"-type={recordType} {host}",
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                UseShellExecute = false,
                CreateNoWindow = true
            };

            using var process = Process.Start(info);
            if (process == null)
            {
                Console.WriteLine($"DNS: Unable to start nslookup for {recordType} record.");
                return;
            }

            string output = await process.StandardOutput.ReadToEndAsync();
            string error = await process.StandardError.ReadToEndAsync();
            await process.WaitForExitAsync();

            if (!string.IsNullOrWhiteSpace(error))
            {
                Console.WriteLine($"DNS {recordType}: {error.Trim()}");
                return;
            }

            Console.WriteLine($"DNS {recordType} record(s):");
            foreach (var line in output.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries))
            {
                Console.WriteLine($" - {line.Trim()}");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"DNS {recordType}: Exception - {ex.Message}");
        }
    }

    static async Task PerformWhois(string domain)
    {
        string whoisServer = "whois.iana.org";
        if (domain.EndsWith(".com", StringComparison.OrdinalIgnoreCase) ||
            domain.EndsWith(".net", StringComparison.OrdinalIgnoreCase))
        {
            whoisServer = "whois.verisign-grs.com";
        }
        else if (domain.EndsWith(".org", StringComparison.OrdinalIgnoreCase))
        {
            whoisServer = "whois.pir.org";
        }
        else if (domain.EndsWith(".edu", StringComparison.OrdinalIgnoreCase))
        {
            whoisServer = "whois.educause.edu";
        }

        try
        {
            using var client = new TcpClient();
            await client.ConnectAsync(whoisServer, 43);
            using var stream = client.GetStream();
            using var writer = new StreamWriter(stream) { NewLine = "\r\n", AutoFlush = true };
            using var reader = new StreamReader(stream);

            await writer.WriteLineAsync(domain);
            string response = await reader.ReadToEndAsync();
            var lines = response.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);

            Console.WriteLine($"WHOIS ({whoisServer}) output:");
            for (int i = 0; i < Math.Min(lines.Length, 25); i++)
            {
                Console.WriteLine(lines[i]);
            }
            if (lines.Length > 25)
            {
                Console.WriteLine("...output truncated...");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"WHOIS: Exception - {ex.Message}");
        }
    }

    static async Task CheckInstagram(string username)
    {
        try
        {
            string url = $"https://www.instagram.com/{username}/";
            var request = new HttpRequestMessage(HttpMethod.Get, url);
            request.Headers.Add("User-Agent", "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/91.0.4472.124 Safari/537.36");
            HttpResponseMessage response = await client.SendAsync(request);
            if (response.IsSuccessStatusCode)
            {
                string html = await response.Content.ReadAsStringAsync();
                var doc = new HtmlDocument();
                doc.LoadHtml(html);

                string title = doc.DocumentNode.SelectSingleNode("//meta[@property='og:title']")?.GetAttributeValue("content", "N/A") ?? "N/A";
                string description = doc.DocumentNode.SelectSingleNode("//meta[@property='og:description']")?.GetAttributeValue("content", "N/A") ?? "N/A";
                string canonical = doc.DocumentNode.SelectSingleNode("//link[@rel='canonical']")?.GetAttributeValue("href", "N/A") ?? "N/A";

                Console.WriteLine($"Instagram: User @{username} exists.");
                Console.WriteLine($"Title: {title}");
                Console.WriteLine($"Description: {description}");
                Console.WriteLine($"Canonical URL: {canonical}");
            }
            else if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
            {
                Console.WriteLine($"Instagram: User @{username} not found.");
            }
            else
            {
                Console.WriteLine($"Instagram: Error - {response.StatusCode}");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Instagram: Exception - {ex.Message}");
        }
    }

    static async Task CheckReddit(string username)
    {
        try
        {
            string url = $"https://www.reddit.com/user/{username}/about.json";
            var request = new HttpRequestMessage(HttpMethod.Get, url);
            request.Headers.Add("User-Agent", "OSINT-Tool/1.0");
            HttpResponseMessage response = await client.SendAsync(request);
            if (response.IsSuccessStatusCode)
            {
                string json = await response.Content.ReadAsStringAsync();
                var root = JsonSerializer.Deserialize<JsonElement>(json);
                if (root.TryGetProperty("data", out JsonElement userData))
                {
                    Console.WriteLine($"Reddit: User found - {userData.GetProperty("name").GetString() ?? username}");
                    Console.WriteLine($"Karma: Link {userData.GetProperty("link_karma").GetInt32()}, Comment {userData.GetProperty("comment_karma").GetInt32()}");
                    Console.WriteLine($"Created UTC: {userData.GetProperty("created_utc").GetDouble()}");
                    Console.WriteLine($"Verified Email: {userData.GetProperty("has_verified_email").GetBoolean()}");
                    Console.WriteLine($"Is Moderator: {userData.GetProperty("is_mod").GetBoolean()}");
                }
                else
                {
                    Console.WriteLine("Reddit: Unexpected response format.");
                }
            }
            else if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
            {
                Console.WriteLine($"Reddit: User {username} not found.");
            }
            else
            {
                Console.WriteLine($"Reddit: Error - {response.StatusCode}");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Reddit: Exception - {ex.Message}");
        }
    }

    static async Task CheckDomain(string input)
    {
        if (string.IsNullOrWhiteSpace(input))
        {
            Console.WriteLine("Domain: Invalid input.");
            return;
        }

        if (!input.Contains("://"))
        {
            input = "http://" + input;
        }

        if (!Uri.TryCreate(input, UriKind.Absolute, out Uri? uri))
        {
            Console.WriteLine("Domain: Unable to parse website or domain.");
            return;
        }

        string host = uri.Host;
        Console.WriteLine($"Domain: Checking {host}");
        await CheckDNSRecords(host);
        await PerformWhois(host);

        try
        {
            var request = new HttpRequestMessage(HttpMethod.Get, uri);
            request.Headers.Add("User-Agent", "OSINT-Tool/1.0");
            HttpResponseMessage response = await client.SendAsync(request);
            Console.WriteLine($"HTTP: Status {response.StatusCode}");
            if (response.IsSuccessStatusCode)
            {
                string html = await response.Content.ReadAsStringAsync();
                var doc = new HtmlDocument();
                doc.LoadHtml(html);

                string title = doc.DocumentNode.SelectSingleNode("//title")?.InnerText.Trim() ?? "N/A";
                string description = doc.DocumentNode.SelectSingleNode("//meta[@name='description']")?.GetAttributeValue("content", "N/A") ?? "N/A";
                string server = response.Headers.Server?.ToString() ?? "Unknown";

                Console.WriteLine($"Site title: {title}");
                Console.WriteLine($"Meta description: {description}");
                Console.WriteLine($"Server header: {server}");
                CheckSecurityHeaders(response);
                await CheckRobotsTxt(uri);
                await EnumerateSubdomains(host);
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"HTTP: Exception - {ex.Message}");
        }
    }

    static void CheckSecurityHeaders(HttpResponseMessage response)
    {
        Console.WriteLine("Security headers:");
        var headers = response.Headers;
        var secHeaders = new[]
        {
            "Strict-Transport-Security",
            "X-Content-Type-Options",
            "X-Frame-Options",
            "Content-Security-Policy",
            "Referrer-Policy",
            "Permissions-Policy"
        };

        bool found = false;
        foreach (var key in secHeaders)
        {
            if (response.Headers.TryGetValues(key, out var values))
            {
                found = true;
                Console.WriteLine($" - {key}: {string.Join(", ", values)}");
            }
        }

        if (!found)
        {
            Console.WriteLine(" - No common security headers found.");
        }
    }

    static async Task CheckRobotsTxt(Uri uri)
    {
        try
        {
            var robotsUri = new Uri(uri, "/robots.txt");
            var request = new HttpRequestMessage(HttpMethod.Get, robotsUri);
            request.Headers.Add("User-Agent", "OSINT-Tool/1.0");
            HttpResponseMessage response = await client.SendAsync(request);
            if (response.IsSuccessStatusCode)
            {
                Console.WriteLine("robots.txt contents:");
                string content = await response.Content.ReadAsStringAsync();
                foreach (string? line in content.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries))
                {
                    Console.WriteLine($" - {line}");
                }
            }
            else
            {
                Console.WriteLine("robots.txt: not found or inaccessible.");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"robots.txt: Exception - {ex.Message}");
        }
    }

    static async Task EnumerateSubdomains(string host)
    {
        try
        {
            string query = Uri.EscapeDataString($"%25.{host}");
            string url = $"https://crt.sh/?q={query}&output=json";
            HttpResponseMessage response = await client.GetAsync(url);
            if (!response.IsSuccessStatusCode)
            {
                Console.WriteLine($"Subdomains: Unable to query crt.sh - {response.StatusCode}");
                return;
            }

            string json = await response.Content.ReadAsStringAsync();
            var entries = JsonSerializer.Deserialize<JsonElement>(json);
            if (entries.ValueKind != JsonValueKind.Array)
            {
                Console.WriteLine("Subdomains: Unexpected crt.sh response.");
                return;
            }

            var subdomains = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            foreach (var entry in entries.EnumerateArray())
            {
                if (entry.TryGetProperty("name_value", out var nameValue))
                {
                    string names = nameValue.GetString() ?? string.Empty;
                    foreach (string sub in names.Split(new[] { '\n' }, StringSplitOptions.RemoveEmptyEntries))
                    {
                        string trimmed = sub.Trim();
                        if (!string.IsNullOrEmpty(trimmed) && trimmed.EndsWith(host, StringComparison.OrdinalIgnoreCase))
                        {
                            subdomains.Add(trimmed);
                        }
                    }
                }
            }

            Console.WriteLine($"Subdomains found: {subdomains.Count}");
            foreach (var subdomain in subdomains)
            {
                Console.WriteLine($" - {subdomain}");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Subdomains: Exception - {ex.Message}");
        }
    }

    static async Task CheckDiscord(string? userId, string? token)
    {
        if (string.IsNullOrEmpty(token) || string.IsNullOrEmpty(userId))
        {
            Console.WriteLine("Discord: Bot token and user ID required. Skipping.");
            return;
        }

        try
        {
            string url = $"https://discord.com/api/v9/users/{userId}";
            var request = new HttpRequestMessage(HttpMethod.Get, url);
            request.Headers.Add("Authorization", $"Bot {token}");
            HttpResponseMessage response = await client.SendAsync(request);
            if (response.IsSuccessStatusCode)
            {
                string json = await response.Content.ReadAsStringAsync();
                var user = JsonSerializer.Deserialize<DiscordUser>(json);
                if (user != null)
                {
                    Console.WriteLine($"Discord: User found - {user.username}#{user.discriminator}");
                    Console.WriteLine($"ID: {user.id}");
                    Console.WriteLine($"Avatar: {user.avatar ?? "None"}");
                    Console.WriteLine($"Bot: {user.bot}");
                    Console.WriteLine($"System: {user.system}");
                    Console.WriteLine($"MFA: {user.mfa_enabled}");
                    Console.WriteLine($"Banner: {user.banner ?? "None"}");
                    Console.WriteLine($"Accent Color: {user.accent_color?.ToString() ?? "None"}");
                    Console.WriteLine($"Locale: {user.locale ?? "N/A"}");
                    Console.WriteLine($"Verified: {user.verified}");
                    Console.WriteLine($"Email: {user.email ?? "N/A"}");
                    Console.WriteLine($"Flags: {user.flags?.ToString() ?? "None"}");
                    Console.WriteLine($"Premium Type: {user.premium_type?.ToString() ?? "None"}");
                    Console.WriteLine($"Public Flags: {user.public_flags?.ToString() ?? "None"}");
                }
                else
                {
                    Console.WriteLine("Discord: Failed to parse user data.");
                }
            }
            else if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
            {
                Console.WriteLine("Discord: User not found.");
            }
            else if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized)
            {
                Console.WriteLine("Discord: Invalid token.");
            }
            else
            {
                Console.WriteLine($"Discord: Error - {response.StatusCode}");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Discord: Exception - {ex.Message}");
        }
    }

    static async Task GetIPInfo(string ip)
    {
        try
        {
            string url = $"http://ip-api.com/json/{ip}";
            HttpResponseMessage response = await client.GetAsync(url);
            if (response.IsSuccessStatusCode)
            {
                string json = await response.Content.ReadAsStringAsync();
                var info = JsonSerializer.Deserialize<IPInfo>(json);
                if (info != null)
                {
                    Console.WriteLine($"IP: {info.query ?? ip}");
                    Console.WriteLine($"Country: {info.country ?? "N/A"}");
                    Console.WriteLine($"Region: {info.regionName ?? "N/A"}");
                    Console.WriteLine($"City: {info.city ?? "N/A"}");
                    Console.WriteLine($"ISP: {info.isp ?? "N/A"}");
                    Console.WriteLine($"Org: {info.org ?? "N/A"}");
                }
                else
                {
                    Console.WriteLine("IP Info: Failed to parse data.");
                }
            }
            else
            {
                Console.WriteLine($"IP Info: Error - {response.StatusCode}");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"IP Info: Exception - {ex.Message}");
        }
    }
}

class GitHubUser
{
    public string? login { get; set; }
    public string? name { get; set; }
    public string? bio { get; set; }
    public int followers { get; set; }
    public int following { get; set; }
    public int public_repos { get; set; }
    public string? location { get; set; }
}

class IPInfo
{
    public string? query { get; set; }
    public string? country { get; set; }
    public string? regionName { get; set; }
    public string? city { get; set; }
    public string? isp { get; set; }
    public string? org { get; set; }
}

class DiscordUser
{
    public string? id { get; set; }
    public string? username { get; set; }
    public string? discriminator { get; set; }
    public string? avatar { get; set; }
    public bool? bot { get; set; }
    public bool? system { get; set; }
    public bool? mfa_enabled { get; set; }
    public string? banner { get; set; }
    public int? accent_color { get; set; }
    public string? locale { get; set; }
    public bool? verified { get; set; }
    public string? email { get; set; }
    public int? flags { get; set; }
    public int? premium_type { get; set; }
    public int? public_flags { get; set; }
}
// Reddit JSON response does not need a typed model for the fields used in this tool.
