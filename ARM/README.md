# ARM - Mobile Android Application

A .NET MAUI mobile application featuring a modern login interface with authentication functionality.

## Features

### Login Module
- **Modern UI Design**: Matches the provided design specifications with light blue background (#A8C8E1)
- **Decorative Elements**: Three non-functional design elements (Academic, Resource, Management)
- **Authentication System**: 
  - Demo account credentials: 
    - Username: `pogeako` (case-insensitive)
    - Password: `pogeako123`
- **User Experience**:
  - Loading indicators during authentication
  - Error handling with user-friendly messages
  - Success feedback
  - "Forgot Password?" helper showing demo credentials

### Main Application
- **Welcome Screen**: Displays user information and application features
- **Feature Cards**: Visual representation of Academic, Resource, and Management sections
- **Logout Functionality**: Secure logout with confirmation dialog

## Technical Stack

- **.NET MAUI**: Cross-platform mobile development framework
- **C#**: Programming language
- **XAML**: User interface markup
- **Target Platforms**: Android (primary), iOS, Windows, macOS

## Project Structure

```
ARM/
├── Pages/
│   ├── LoginModule.xaml          # Login page UI
│   └── LoginModule.xaml.cs       # Login page logic
├── Resources/
│   ├── Styles/                   # Application styles and colors
│   ├── Images/                   # Application images
│   └── Fonts/                    # Custom fonts
├── Platforms/
│   └── Android/                  # Android-specific configurations
├── App.xaml                      # Application resources
├── App.xaml.cs                   # Application startup logic
├── AppShell.xaml                 # Shell navigation structure
├── MainPage.xaml                 # Main page UI
├── MainPage.xaml.cs              # Main page logic
└── MauiProgram.cs               # MAUI configuration
```

## Getting Started

### Prerequisites
- Visual Studio 2022 with .NET MAUI workload
- .NET 9.0 SDK
- Android SDK (for Android development)

### Running the Application
1. Open `ARM.sln` in Visual Studio 2022
2. Select your target device/emulator
3. Build and run the application (F5)

### Demo Login
- **Username**: `pogeako` (case-insensitive)
- **Password**: `pogeako123`

## Design Specifications

### Colors
- **Background**: `#A8C8E1` (Light Blue)
- **Academic Element**: `#1E5F8B` (Blue)
- **Resource Element**: `#F4D03F` (Yellow)
- **Management Element**: `#5D6D7E` (Gray)
- **Login Form**: `White` with rounded corners and shadow
- **Primary Button**: `#1E5F8B` (Blue)

### UI Components
- **Rounded Borders**: Consistent 15-25px border radius
- **Shadows**: Subtle drop shadows for depth
- **Typography**: Clear hierarchy with proper font sizes
- **Input Fields**: Underlined style matching the design
- **Responsive Layout**: Adapts to different screen sizes

## Authentication Flow

1. **Login Page**: User enters credentials
2. **Validation**: Client-side validation for empty fields
3. **Authentication**: Validates against demo credentials
4. **Loading State**: Shows loading indicator during authentication
5. **Success**: Navigates to main application
6. **Error Handling**: Displays appropriate error messages

## Development Notes

- The Academic, Resource, and Management elements are purely decorative (non-functional) as requested
- Authentication is implemented with hardcoded demo credentials for demonstration purposes
- The application uses modern MAUI features like Border controls and Shell navigation
- Responsive design ensures compatibility across different Android device sizes

## Future Enhancements

- Integration with real authentication services
- Functional Academic, Resource, and Management modules
- User session management
- Secure credential storage
- Additional security features (biometric login, etc.)

## License

This is a demo application created for educational/demonstration purposes.
