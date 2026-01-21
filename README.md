# TestRepo - Security Vulnerability Test Repository

This repository contains intentionally vulnerable code across multiple programming languages to test the CodeReview application's security scanning capabilities.

## ⚠️ WARNING
**DO NOT use any code from this repository in production!** All files contain intentional security vulnerabilities for testing purposes only.

## Files and Vulnerabilities

### Python (`vulnerable_python.py`)
Tests: **Bandit**, **Semgrep**, **Pylint Security**
- Hardcoded credentials (API keys, passwords)
- SQL injection vulnerabilities
- Command injection (os.system, subprocess.call)
- Weak cryptography (MD5, SHA1)
- Insecure deserialization (pickle)
- Path traversal
- Eval injection
- Weak random for security
- Assert in production code
- Debug mode enabled
- Bind to all interfaces (0.0.0.0)

### JavaScript (`vulnerable_javascript.js`)
Tests: **ESLint Security**, **NodeJsScan**
- Hardcoded secrets (API keys, AWS credentials)
- SQL injection
- Command injection (exec)
- XSS vulnerabilities
- Weak cryptography (DES)
- Insecure random (Math.random)
- Path traversal
- Eval injection
- Insecure cookie settings
- Regular expression DOS (ReDoS)
- Prototype pollution
- CORS misconfiguration

### Java (`VulnerableJava.java`)
Tests: **SpotBugs**
- Hardcoded credentials
- SQL injection
- Command injection
- Path traversal
- Weak cryptography (MD5, SHA1)
- Insecure random
- Insecure deserialization (ObjectInputStream)
- XSS vulnerabilities
- XXE (XML External Entity)
- LDAP injection
- Null pointer dereference
- Resource leaks

### Go (`vulnerable_go.go`)
Tests: **Gosec**
- Hardcoded credentials
- Weak cryptography (MD5, SHA1)
- SQL injection
- Command injection
- Path traversal
- Weak random
- Insecure file permissions (0777)
- Bind to all interfaces
- XSS vulnerabilities
- Unhandled errors
- Integer overflow potential

### Ruby (`vulnerable_ruby.rb`)
Tests: **Brakeman**
- Hardcoded credentials
- SQL injection
- Command injection (system, backticks)
- XSS vulnerabilities
- Weak cryptography (MD5, SHA1)
- Eval injection
- Path traversal
- Mass assignment
- Insecure deserialization (Marshal.load)
- Open redirect
- Missing CSRF protection
- Weak random
- Dynamic render path
- Unsafe reflection

### C# (`vulnerable_csharp.cs`)
Tests: **Security Code Scan**
- Hardcoded credentials
- SQL injection
- Command injection
- XSS vulnerabilities
- Path traversal
- Weak cryptography (MD5, SHA1, DES)
- Insecure random
- LDAP injection
- XXE vulnerability
- Insecure cookies
- Open redirect
- Missing CSRF protection
- Insecure deserialization (BinaryFormatter)
- Information disclosure

### PHP (`vulnerable_php.php`)
Tests: **PHPCS Security**
- Hardcoded credentials
- SQL injection (GET and POST)
- XSS vulnerabilities
- Command injection (system, exec, shell_exec)
- Path traversal
- Weak cryptography (MD5, SHA1)
- Eval injection
- File inclusion vulnerabilities
- Insecure deserialization (unserialize)
- LDAP injection
- Weak random
- Open redirect
- Unrestricted file upload
- SSRF (Server-Side Request Forgery)
- XXE vulnerability
- Mass assignment
- Insecure session configuration
- Information disclosure

### Dependencies (`requirements.txt`, `package.json`)
Tests: **pip-audit**, **Safety**, **Snyk**, **Trivy**
- Vulnerable Python packages with known CVEs
- Vulnerable Node.js packages with known CVEs
- Outdated dependencies with security issues

### Secrets (`.secrets`)
Tests: **Gitleaks**
- AWS credentials
- API keys (OpenAI, Stripe, GitHub)
- Database credentials
- Private RSA keys
- OAuth tokens
- Slack webhook URLs
- Azure storage keys
- JWT secrets
- SendGrid API keys
- Twilio credentials

## Git Commits

The repository contains 6 commits:
1. Python vulnerabilities: SQL injection, command injection, weak crypto
2. JavaScript/Node.js vulnerabilities: XSS, CORS issues, eval injection
3. Java vulnerabilities: XXE, LDAP injection, insecure deserialization
4. Go and Ruby vulnerabilities: weak random, path traversal
5. C# and PHP vulnerabilities: open redirect, file upload issues
6. Vulnerable dependencies and exposed secrets

## Testing with CodeReview

To test this repository with the CodeReview application:

1. Start the CodeReview backend:
   ```powershell
   cd c:\Users\Omars\Repos\CodeReview
   .\.venv\Scripts\Activate.ps1
   python -m src.main
   ```

2. Start the ChampFrontend:
   ```powershell
   cd c:\Users\Omars\Repos\ChampFrontend\frontend
   npm run dev
   ```

3. Use the local path in CodeReview:
   - Path: `c:\Users\Omars\Repos\TestRepo`
   - Or upload as a zip file

4. Expected scanner results:
   - **Bandit**: 15+ Python security issues
   - **Semgrep**: Cross-language security patterns
   - **Gitleaks**: 15+ exposed secrets
   - **pip-audit**: 10+ vulnerable Python packages
   - **Safety**: Vulnerable dependencies
   - **Snyk Code**: Code vulnerabilities across languages
   - **Trivy**: Container and dependency issues
   - **Pylint Security**: Python security issues
   - **ESLint Security**: JavaScript security issues
   - **NodeJsScan**: Node.js specific vulnerabilities
   - **Gosec**: Go security issues
   - **Brakeman**: Ruby on Rails security issues
   - **SpotBugs**: Java security issues
   - **Security Code Scan**: C# security issues
   - **PHPCS Security**: PHP security issues

## License

This is test code only. Not licensed for any use beyond testing security scanning tools.
