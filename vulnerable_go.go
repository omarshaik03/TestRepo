/**
 * Go file with security vulnerabilities for testing Gosec
 */

package main

import (
    "crypto/md5"
    "crypto/sha1"
    "database/sql"
    "fmt"
    "io/ioutil"
    "math/rand"
    "net/http"
    "os"
    "os/exec"
)

// Hardcoded credentials (G101)
const APIKey = "sk-1234567890abcdef"
const Password = "admin123"
const SecretToken = "supersecrettoken123"

var databasePassword = "mydbpassword"

// Weak cryptography - MD5 (G401)
func weakHashMD5(data string) string {
    h := md5.New()
    h.Write([]byte(data))
    return fmt.Sprintf("%x", h.Sum(nil))
}

// Weak cryptography - SHA1 (G401)
func weakHashSHA1(data string) string {
    h := sha1.New()
    h.Write([]byte(data))
    return fmt.Sprintf("%x", h.Sum(nil))
}

// SQL Injection (G201)
func getUser(db *sql.DB, userID string) error {
    query := fmt.Sprintf("SELECT * FROM users WHERE id = %s", userID)
    _, err := db.Query(query) // SQL injection
    return err
}

// Command Injection (G204)
func executeCommand(command string) error {
    cmd := exec.Command("sh", "-c", command) // Command injection
    return cmd.Run()
}

// Path Traversal (G304)
func readFile(filename string) ([]byte, error) {
    return ioutil.ReadFile(filename) // Path traversal
}

// Weak random (G404)
func generateToken() int {
    return rand.Intn(999999) // Weak random for security
}

// Insecure permissions (G302)
func writeFile(filename string, data []byte) error {
    return ioutil.WriteFile(filename, data, 0777) // Insecure file permissions
}

// Bind to all interfaces (G102)
func startServer() {
    http.HandleFunc("/", handler)
    http.ListenAndServe("0.0.0.0:8080", nil) // Binding to all interfaces
}

// XSS vulnerability
func handler(w http.ResponseWriter, r *http.Request) {
    userInput := r.URL.Query().Get("input")
    fmt.Fprintf(w, "<html><body>%s</body></html>", userInput) // XSS
}

// Subprocess with variable command (G204)
func runUserCommand(userCmd string) error {
    cmd := exec.Command(userCmd) // Subprocess launched with variable
    return cmd.Run()
}

// Dangerous file permissions (G301)
func createDirectory(path string) error {
    return os.Mkdir(path, 0777) // Overly permissive directory
}

// Deferred file close without error check (G307)
func processFile(filename string) error {
    file, err := os.Open(filename)
    if err != nil {
        return err
    }
    defer file.Close() // Error not checked

    // Process file
    return nil
}

// Integer overflow potential (G115)
func calculateSize(userInput int) int {
    size := userInput * 1024 * 1024 // Potential integer overflow
    return size
}

// Unhandled errors (G104)
func copyFile(src, dst string) {
    data, _ := ioutil.ReadFile(src) // Error ignored
    ioutil.WriteFile(dst, data, 0644) // Error ignored
}

// Eval-like behavior with template
func evaluateTemplate(userTemplate string) {
    // Using text/template with user input can be dangerous
    fmt.Println(userTemplate)
}

func main() {
    fmt.Println("Vulnerable Go application")
    startServer()
}
