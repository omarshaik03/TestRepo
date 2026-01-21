/**
 * Java file with security vulnerabilities for testing SpotBugs
 */

import java.io.*;
import java.sql.*;
import java.security.MessageDigest;
import java.util.Random;
import javax.servlet.http.*;

public class VulnerableJava {

    // Hardcoded credentials
    private static final String PASSWORD = "admin123";
    private static final String API_KEY = "sk-1234567890abcdef";
    private static final String DB_URL = "jdbc:mysql://localhost/db?password=secret123";

    // SQL Injection
    public User getUser(String userId) throws SQLException {
        Connection conn = DriverManager.getConnection(DB_URL);
        Statement stmt = conn.createStatement();
        String query = "SELECT * FROM users WHERE id = " + userId;  // SQL injection
        ResultSet rs = stmt.executeQuery(query);
        return null;
    }

    // Command Injection
    public void executeCommand(String command) throws IOException {
        Runtime.getRuntime().exec(command);  // Command injection
    }

    // Path Traversal
    public String readFile(String filename) throws IOException {
        FileInputStream fis = new FileInputStream(filename);  // Path traversal
        BufferedReader br = new BufferedReader(new InputStreamReader(fis));
        return br.readLine();
    }

    // Weak cryptography - MD5
    public String hashPasswordMD5(String password) throws Exception {
        MessageDigest md = MessageDigest.getInstance("MD5");  // Weak hash
        byte[] hash = md.digest(password.getBytes());
        return new String(hash);
    }

    // Weak cryptography - SHA1
    public String hashPasswordSHA1(String password) throws Exception {
        MessageDigest md = MessageDigest.getInstance("SHA1");  // Weak hash
        byte[] hash = md.digest(password.getBytes());
        return new String(hash);
    }

    // Insecure random
    public String generateToken() {
        Random rand = new Random();  // Weak random for security purposes
        return String.valueOf(rand.nextInt(999999));
    }

    // Deserialization vulnerability
    public Object deserializeObject(InputStream input) throws Exception {
        ObjectInputStream ois = new ObjectInputStream(input);  // Insecure deserialization
        return ois.readObject();
    }

    // XSS vulnerability
    public void displayUserInput(HttpServletRequest request, HttpServletResponse response) throws IOException {
        String userInput = request.getParameter("input");
        response.getWriter().write("<html><body>" + userInput + "</body></html>");  // XSS
    }

    // XXE vulnerability
    public void parseXML(String xml) throws Exception {
        javax.xml.parsers.DocumentBuilderFactory factory =
            javax.xml.parsers.DocumentBuilderFactory.newInstance();
        // XXE vulnerability - external entities not disabled
        javax.xml.parsers.DocumentBuilder builder = factory.newDocumentBuilder();
        builder.parse(new ByteArrayInputStream(xml.getBytes()));
    }

    // LDAP Injection
    public void searchLDAP(String username) throws Exception {
        javax.naming.directory.DirContext ctx = null;
        String filter = "(uid=" + username + ")";  // LDAP injection
        ctx.search("ou=users,dc=example,dc=com", filter, null);
    }

    // Null pointer dereference potential
    public void processData(String data) {
        String result = data.toLowerCase();  // Null pointer if data is null
        System.out.println(result);
    }

    // Resource leak
    public String readFileWithLeak(String path) throws IOException {
        FileReader fr = new FileReader(path);  // Resource leak - not closed
        BufferedReader br = new BufferedReader(fr);
        return br.readLine();
    }
}

class User {
    private String id;
    private String name;
}
