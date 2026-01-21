# Ruby file with security vulnerabilities for testing Brakeman
# Rails application code

require 'sinatra'
require 'digest'
require 'json'

# Hardcoded credentials
API_KEY = "sk-1234567890abcdef"
PASSWORD = "admin123"
DB_PASSWORD = "mydbpassword"

# SQL Injection
get '/user' do
  user_id = params[:id]
  # SQL injection vulnerability
  query = "SELECT * FROM users WHERE id = #{user_id}"
  # db.execute(query)
  query
end

# Command Injection
get '/execute' do
  command = params[:cmd]
  system(command)  # Command injection
  `#{command}`     # Command injection via backticks
end

# XSS vulnerability
get '/search' do
  query = params[:q]
  "<html><body>Results for: #{query}</body></html>"  # XSS
end

# Weak cryptography - MD5
def weak_hash_md5(data)
  Digest::MD5.hexdigest(data)  # Weak hash
end

# Weak cryptography - SHA1
def weak_hash_sha1(data)
  Digest::SHA1.hexdigest(data)  # Weak hash
end

# Eval injection
get '/calculate' do
  expression = params[:expr]
  result = eval(expression)  # Eval is dangerous
  "Result: #{result}"
end

# Path traversal
get '/read_file' do
  filename = params[:file]
  File.read(filename)  # Path traversal
end

# Mass assignment vulnerability
post '/user' do
  user = User.new(params[:user])  # Mass assignment vulnerability
  user.save
end

# Insecure deserialization
get '/deserialize' do
  data = params[:data]
  Marshal.load(Base64.decode64(data))  # Insecure deserialization
end

# Open redirect
get '/redirect' do
  url = params[:url]
  redirect url  # Open redirect vulnerability
end

# CSRF missing
post '/delete_account' do
  # No CSRF protection
  user_id = params[:id]
  # delete_user(user_id)
  "Account deleted"
end

# Weak random
def generate_token
  rand(999999)  # Weak random for security
end

# Dynamic render path
get '/render' do
  template = params[:template]
  render template  # Dynamic render path
end

# SQL injection in find_by
def get_user_by_email(email)
  User.find_by("email = '#{email}'")  # SQL injection
end

# Unsafe reflection
get '/call_method' do
  method_name = params[:method]
  self.send(method_name)  # Dangerous method invocation
end

# Unvalidated redirect
get '/goto' do
  redirect_to params[:url]  # Unvalidated redirect
end

class User
  attr_accessor :id, :name, :email, :is_admin
end
