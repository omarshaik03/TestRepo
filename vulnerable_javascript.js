/**
 * JavaScript file with security vulnerabilities for testing ESLint Security and NodeJsScan
 */

const express = require('express');
const crypto = require('crypto');
const { exec } = require('child_process');
const app = express();

// Hardcoded secrets
const API_KEY = "sk-1234567890abcdef";
const AWS_SECRET = "wJalrXUtnFEMI/K7MDENG/bPxRfiCYEXAMPLEKEY";
const DB_PASSWORD = "mypassword123";

// SQL Injection
app.get('/user', (req, res) => {
    const userId = req.query.id;
    const query = `SELECT * FROM users WHERE id = ${userId}`;  // SQL injection
    // database.query(query);
    res.send(query);
});

// Command Injection
app.get('/execute', (req, res) => {
    const command = req.query.cmd;
    exec(command, (error, stdout, stderr) => {  // Command injection
        res.send(stdout);
    });
});

// XSS Vulnerability
app.get('/search', (req, res) => {
    const query = req.query.q;
    res.send(`<html><body>Results for: ${query}</body></html>`);  // XSS
});

// Weak cryptography
function weakEncrypt(data) {
    const cipher = crypto.createCipher('des', 'password');  // Weak algorithm DES
    return cipher.update(data, 'utf8', 'hex') + cipher.final('hex');
}

// Insecure random
function generateSessionId() {
    return Math.random().toString(36).substring(7);  // Weak random for security
}

// Path traversal
const fs = require('fs');
app.get('/download', (req, res) => {
    const filename = req.query.file;
    fs.readFile(filename, (err, data) => {  // Path traversal
        res.send(data);
    });
});

// Eval injection
app.get('/calc', (req, res) => {
    const expression = req.query.expr;
    const result = eval(expression);  // Eval is dangerous
    res.send(`Result: ${result}`);
});

// Insecure cookie settings
app.use((req, res, next) => {
    res.cookie('session', 'value', { secure: false, httpOnly: false });  // Insecure cookie
    next();
});

// Regular expression DOS (ReDoS)
function validateEmail(email) {
    const regex = /^([a-zA-Z0-9]+)*@[a-zA-Z0-9]+\.[a-zA-Z]+$/;  // Catastrophic backtracking
    return regex.test(email);
}

// Prototype pollution
function merge(target, source) {
    for (let key in source) {
        target[key] = source[key];  // Prototype pollution vulnerability
    }
    return target;
}

// CORS misconfiguration
app.use((req, res, next) => {
    res.header('Access-Control-Allow-Origin', '*');  // Overly permissive CORS
    next();
});

app.listen(3000, () => {
    console.log('Server running on port 3000');
});
