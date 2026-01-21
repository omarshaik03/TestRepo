<?php
/**
 * PHP file with security vulnerabilities for testing PHPCS Security
 */

// Hardcoded credentials
$api_key = "sk-1234567890abcdef";
$password = "admin123";
$db_password = "mydbpassword";

// Database connection with hardcoded password
$conn = mysqli_connect("localhost", "root", "password123", "mydb");

// SQL Injection
function getUser($userId) {
    global $conn;
    $query = "SELECT * FROM users WHERE id = " . $userId;  // SQL injection
    $result = mysqli_query($conn, $query);
    return $result;
}

// SQL Injection with $_GET
if (isset($_GET['id'])) {
    $user_id = $_GET['id'];
    $query = "SELECT * FROM users WHERE id = '$user_id'";  // SQL injection
    mysqli_query($conn, $query);
}

// XSS vulnerability
function displayMessage() {
    echo "<html><body>Welcome " . $_GET['name'] . "</body></html>";  // XSS
}

// Command Injection
function executeCommand() {
    $cmd = $_GET['cmd'];
    system($cmd);  // Command injection
    exec($cmd);    // Command injection
    shell_exec($cmd);  // Command injection
}

// Path Traversal
function readFile() {
    $filename = $_GET['file'];
    $content = file_get_contents($filename);  // Path traversal
    echo $content;
}

// Weak cryptography - MD5
function hashPasswordMD5($password) {
    return md5($password);  // Weak hash
}

// Weak cryptography - SHA1
function hashPasswordSHA1($password) {
    return sha1($password);  // Weak hash
}

// Eval injection
function calculate() {
    $expression = $_GET['expr'];
    eval($expression);  // Eval is dangerous
}

// Include injection
function loadPage() {
    $page = $_GET['page'];
    include($page . ".php");  // File inclusion vulnerability
    require($page . ".php");  // File inclusion vulnerability
}

// Unserialize vulnerability
function deserializeData() {
    $data = $_GET['data'];
    $obj = unserialize($data);  // Insecure deserialization
    return $obj;
}

// LDAP Injection
function searchLDAP() {
    $username = $_GET['username'];
    $filter = "(uid=" . $username . ")";  // LDAP injection
    // ldap_search($connection, "dc=example,dc=com", $filter);
}

// Weak random
function generateToken() {
    return rand(100000, 999999);  // Weak random for security
}

// Open redirect
function redirect() {
    $url = $_GET['url'];
    header("Location: " . $url);  // Open redirect
    exit();
}

// File upload without validation
function uploadFile() {
    $target = "uploads/" . basename($_FILES["file"]["name"]);
    move_uploaded_file($_FILES["file"]["tmp_name"], $target);  // Unrestricted file upload
}

// SQL Injection with POST
if ($_SERVER['REQUEST_METHOD'] === 'POST') {
    $username = $_POST['username'];
    $password = $_POST['password'];
    $query = "SELECT * FROM users WHERE username='$username' AND password='$password'";  // SQL injection
    mysqli_query($conn, $query);
}

// SSRF vulnerability
function fetchURL() {
    $url = $_GET['url'];
    $content = file_get_contents($url);  // SSRF
    echo $content;
}

// XXE vulnerability
function parseXML() {
    $xml = $_POST['xml'];
    $doc = simplexml_load_string($xml);  // XXE vulnerability
    return $doc;
}

// Mass assignment
class User {
    public $id;
    public $username;
    public $is_admin;

    public function __construct($data) {
        foreach ($data as $key => $value) {
            $this->$key = $value;  // Mass assignment vulnerability
        }
    }
}

// Insecure session configuration
ini_set('session.cookie_secure', '0');  // Insecure cookie
ini_set('session.cookie_httponly', '0');  // Not HttpOnly
session_start();

// Information disclosure
error_reporting(E_ALL);  // Display all errors in production
ini_set('display_errors', '1');

?>
