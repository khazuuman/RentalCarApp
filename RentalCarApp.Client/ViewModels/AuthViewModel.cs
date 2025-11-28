using Microsoft.AspNetCore.Components;
using RentalCarApp.Client.Interfaces;
using RentalCarApp.Client.Services;
using Shared.Models.Requests;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;

namespace RentalCarApp.Client.ViewModels
{
    public class AuthViewModel : INotifyPropertyChanged
    {
        private readonly IAuthService _authService;
        private readonly NavigationManager _navigationManager;
        private readonly ToastService _toastService;
        // Login 
        private string? _loginUsername;
        private string? _loginPassword;

        // Register 
        private string? _registerUsername;
        private string? _registerEmail;
        private string? _registerPassword;
        private string? _registerConfirmPassword;
        private int _selectedRole;

        // UI State 
        private bool _isLoading;
        private bool _isLoginMode = true; // Toggle between Login/Register

        private static readonly string PasswordPattern = @"^(?=.*[0-9])(?=.*[a-z])(?=.*[A-Z])(?=.*[@#$%^&+=!*_-]).{6,}$";

        public AuthViewModel(IAuthService authService, NavigationManager navigationManager, ToastService toastService)
        {
            _authService = authService;
            _navigationManager = navigationManager;
            _toastService = toastService;
        }

        #region Login Properties

        public string? LoginUsername
        {
            get => _loginUsername;
            set
            {
                _loginUsername = value;
                OnPropertyChanged();
            }
        }

        public string? LoginPassword
        {
            get => _loginPassword;
            set
            {
                _loginPassword = value;
                OnPropertyChanged();
            }
        }

        #endregion

        #region Register Properties

        public string? RegisterUsername
        {
            get => _registerUsername;
            set
            {
                _registerUsername = value;
                OnPropertyChanged();
            }
        }

        public string? RegisterEmail
        {
            get => _registerEmail;
            set
            {
                _registerEmail = value;
                OnPropertyChanged();
            }
        }

        public string? RegisterPassword
        {
            get => _registerPassword;
            set
            {
                _registerPassword = value;
                OnPropertyChanged();
            }
        }

        public string? RegisterConfirmPassword
        {
            get => _registerConfirmPassword;
            set
            {
                _registerConfirmPassword = value;
                OnPropertyChanged();
            }
        }

        public int SelectedRole
        {
            get => _selectedRole;
            set
            {
                _selectedRole = value;
                OnPropertyChanged();
            }
        }
        #endregion

        #region UI State Properties

        public bool IsLoading
        {
            get => _isLoading;
            set
            {
                _isLoading = value;
                OnPropertyChanged();
            }
        }

        public bool IsLoginMode
        {
            get => _isLoginMode;
            set
            {
                _isLoginMode = value;
                OnPropertyChanged();
                ClearForms();
            }
        }

        #endregion

        #region Login Form Validate
        public void ValidateLoginUsername(ChangeEventArgs? e = null)
        {
            if (e != null)
            {
                LoginUsername = e.Value?.ToString();
            }
            ClearFieldError("LoginUsername");
            if (string.IsNullOrWhiteSpace(LoginUsername))
            {
                SetFieldError("LoginUsername", "Username is required.");
            }
        }

        public void ValidateLoginPassword(ChangeEventArgs? e = null)
        {
            if (e != null)
            {
                LoginPassword = e.Value?.ToString();
            }
            ClearFieldError("LoginPassword");
            if (string.IsNullOrWhiteSpace(LoginPassword))
            {
                SetFieldError("LoginPassword", "Password is required.");
            }
        }
        #endregion

        #region Register Form Validate
        public void ValidateRegisterUsername(ChangeEventArgs? e = null)
        {
            if (e != null)
            {
                RegisterUsername = e.Value?.ToString();
            }
            ClearFieldError("RegisterUsername");
            if (string.IsNullOrWhiteSpace(RegisterUsername))
            {
                SetFieldError("RegisterUsername", "Username is required.");
            }
            else if (RegisterUsername.Length < 3)
            {
                SetFieldError("RegisterUsername", "Username require at least 3 characters.");
            }
        }

        public void ValidateRegisterEmail(ChangeEventArgs? e = null)
        {
            if (e != null)
            {
                RegisterEmail = e.Value?.ToString();
            }
            ClearFieldError("RegisterEmail");
            if (string.IsNullOrWhiteSpace(RegisterEmail))
            {
                SetFieldError("RegisterEmail", "Email is required.");
            }
            else if (!IsValidEmail(RegisterEmail))
            {
                SetFieldError("RegisterEmail", "Invalid email.");
            }
        }

        public void ValidateRegisterPassword(ChangeEventArgs? e = null)
        {
            if (e != null)
            {
                RegisterPassword = e.Value?.ToString();
            }
            ClearFieldError("RegisterPassword");
            if (string.IsNullOrWhiteSpace(RegisterPassword))
            {
                SetFieldError("RegisterPassword", "Password is required.");
            }
            else if (!Regex.IsMatch(RegisterPassword, PasswordPattern))
            {
                SetFieldError("RegisterPassword", "Password must be at least 6 characters with uppercase, lowercase, number and special character.");
            }
        }

        public void ValidateRegisterConfirmPassword(ChangeEventArgs? e = null)
        {
            if (e != null)
            {
                RegisterConfirmPassword = e.Value?.ToString();
            }
            ClearFieldError("RegisterConfirmPassword");
            if (string.IsNullOrWhiteSpace(RegisterConfirmPassword))
            {
                SetFieldError("RegisterConfirmPassword", "Confirm password is required.");
            }
            else if (RegisterPassword != RegisterConfirmPassword)
            {
                SetFieldError("RegisterConfirmPassword", "Password and confirm password do not match.");
            }
        }

        public void ValidateSelectdRole(ChangeEventArgs? e = null)
        {
            if (SelectedRole.Equals(-1))
            {
                SetFieldError("SelectedRole", "Please choose your role");
            }
        }
        #endregion

        #region Validation Properties

        public bool IsLoginFormValid =>
            Errors.Count == 0 &&
            !string.IsNullOrWhiteSpace(LoginUsername) &&
            !string.IsNullOrWhiteSpace(LoginPassword);

        public bool IsRegisterFormValid =>
            !string.IsNullOrWhiteSpace(RegisterUsername) &&
            RegisterUsername.Length >= 3 &&
            !string.IsNullOrWhiteSpace(RegisterEmail) &&
            IsValidEmail(RegisterEmail) &&
            !string.IsNullOrWhiteSpace(RegisterPassword) &&
            Regex.IsMatch(RegisterPassword, PasswordPattern) &&
            RegisterPassword == RegisterConfirmPassword;

        #endregion

        #region Methods
        public async Task<bool> LoginAsync()
        {
            ValidateLoginUsername();
            ValidateLoginPassword();
            if (!IsLoginFormValid)
            {
                return false;
            }
            try
            {
                IsLoading = true;
                var request = new LoginRequest
                {
                    Username = LoginUsername,
                    Password = LoginPassword
                };

                var result = await _authService.LoginAsync(request);

                if (result.Success)
                {
                    _toastService.ShowSuccess("Login successfully!");
                    _navigationManager.NavigateTo("/");
                    return true;
                }
                else
                {
                    _toastService.ShowError(result.Message.ToString());
                    return false;
                }
            }
            catch (Exception ex)
            {
                _toastService.ShowError("System has some problem, please try again later!");
                return false;
            }
            finally
            {
                IsLoading = false;
            }
        }

        public async Task<bool> RegisterAsync()
        {
            ValidateRegisterUsername();
            ValidateRegisterEmail();
            ValidateRegisterPassword();
            ValidateRegisterConfirmPassword();
            ValidateSelectdRole();
            if (!IsRegisterFormValid) return false;

            try
            {
                IsLoading = true;

                var request = new RegisterRequest
                {
                    Username = RegisterUsername,
                    Email = RegisterEmail,
                    Password = RegisterPassword,
                    ConfirmPassword = RegisterConfirmPassword,
                    Role = SelectedRole
                };

                var result = await _authService.RegisterAsync(request);

                if (result.Success)
                {
                    _toastService.ShowSuccess("Register successfully! Please login.");
                    SwitchToLoginMode();
                    return true;
                }
                else
                {
                    if (result.Errors.Count > 0)
                    {
                        foreach (var error in result.Errors)
                        {
                            if (error.ErrorCode == 1001)
                            {
                                ClearFieldError("RegisterUsername");
                                SetFieldError("RegisterUsername", error.Message);
                                OnPropertyChanged();

                            }
                            if (error.ErrorCode == 1002)
                            {
                                ClearFieldError("RegisterEmail");
                                SetFieldError("RegisterEmail", error.Message);
                                OnPropertyChanged();
                            }
                        }
                        
                    }
                    else
                    {
                        _toastService.ShowError("Register failed!.");
                    }
                        
                    return false;
                }
            }
            catch (Exception ex)
            {
                _toastService.ShowError("System has some problem, please try again later!");
                return false;
            }
            finally
            {
                IsLoading = false;
            }
        }

        public void SwitchToLoginMode()
        {
            IsLoginMode = true;
            ClearAllFieldErrors();
        }

        public void SwitchToRegisterMode()
        {
            IsLoginMode = false;
            ClearAllFieldErrors();
        }

        private bool IsValidEmail(string? email)
        {
            try
            {
                var addr = new System.Net.Mail.MailAddress(email);
                return addr.Address == email;
            }
            catch
            {
                return false;
            }
        }

        private void ClearForms()
        {
            LoginUsername = null;
            LoginPassword = null;

            RegisterUsername = null;
            RegisterEmail = null;
            RegisterPassword = null;
            RegisterConfirmPassword = null;
            SelectedRole = -1;
        }

        public Dictionary<string, string> Errors { get; private set; } = new();

        public void SetFieldError(string field, string message)
        {
            Errors[field] = message;
            OnPropertyChanged(nameof(Errors));
        }

        public void ClearFieldError(string field)
        {
            if (Errors.ContainsKey(field))
                Errors.Remove(field);
        }

        public void ClearAllFieldErrors()
        {
            Errors.Clear();
        }

        #endregion

        #region INotifyPropertyChanged

        public event PropertyChangedEventHandler? PropertyChanged;

        protected void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        #endregion
    }
}
