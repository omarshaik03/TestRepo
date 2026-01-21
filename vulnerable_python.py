"""
Python file with multiple security vulnerabilities for testing Bandit, Semgrep, and Pylint Security
"""
import os
import pickle
import subprocess
import hashlib
from flask import Flask, request

app = Flask(__name__)

# Hardcoded credentials (Bandit: B105, B106)
API_KEY = "sk-1234567890abcdef"
PASSWORD = "admin123"
SECRET_TOKEN = "supersecrettoken123"

# SQL Injection vulnerability
@app.route('/user')
def get_user():
    user_id = request.args.get('id')
    query = f"SELECT * FROM users WHERE id = {user_id}"  # SQL injection
    return query

# Command Injection (Bandit: B602, B607)
@app.route('/execute')
def execute_command():
    cmd = request.args.get('cmd')
    os.system(cmd)  # Command injection
    subprocess.call(cmd, shell=True)  # Command injection
    return "Command executed"

# Weak cryptography (Bandit: B303, B304, B305)
def weak_hash(data):
    return hashlib.md5(data.encode()).hexdigest()  # Weak hash MD5

def another_weak_hash(data):
    return hashlib.sha1(data.encode()).hexdigest()  # Weak hash SHA1

# Insecure deserialization (Bandit: B301)
def load_data(data):
    return pickle.loads(data)  # Pickle deserialization vulnerability

# Path traversal
@app.route('/read_file')
def read_file():
    filename = request.args.get('file')
    with open(filename, 'r') as f:  # Path traversal
        return f.read()

# Eval injection (Bandit: B307)
def calculate(expression):
    return eval(expression)  # Eval injection

# Weak random (Bandit: B311)
import random
def generate_token():
    return random.randint(1000, 9999)  # Weak random for security

# Assert used in production (Bandit: B101)
def validate_input(data):
    assert len(data) > 0, "Data cannot be empty"  # Assert in production
    return data

# Bind to all interfaces (Bandit: B104)
if __name__ == '__main__':
    app.run(host='0.0.0.0', debug=True)  # Debug mode in production
