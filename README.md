# ApexPOS - Enterprise Hybrid POS System

ApexPOS is a production-ready, professional-grade Hybrid POS system designed for modern enterprises. It features an offline-first desktop application, a secure cloud backend, and a mobile monitoring app.

## Project Structure

- **ApexPOS.Backend**: ASP.NET Core Web API providing centralized management and data synchronization.
- **ApexPOS.Desktop**: .NET WPF application using MVVM architecture and SQLite for offline operations.
- **apexpos_mobile**: Flutter application for real-time store monitoring and analytics.
- **ApexPOS.Shared**: .NET Class Library containing shared models and DTOs.

## Key Features

- **Offline-First Architecture**: Seamlessly operate without internet; data syncs automatically when online.
- **Modern Dashboard**: High-fidelity analytics and real-time monitoring.
- **Secure Authentication**: JWT-based security with role-based access control.
- **Inventory Management**: Comprehensive tracking with low-stock alerts.
- **Cross-Platform Monitoring**: Monitor sales and performance from any mobile device.

## Setup Instructions

### Backend
1. Navigate to `ApexPOS.Backend`.
2. Update `appsettings.json` with your database connection string and JWT settings.
3. Run `dotnet run`.

### Desktop
1. Navigate to `ApexPOS.Desktop`.
2. Run `dotnet run`.

### Mobile
1. Navigate to `apexpos_mobile`.
2. Update `ApiService` with your backend URL.
3. Run `flutter run`.

## Database Schema

The system uses Entity Framework Core to manage the following entities:
- **Product**: Inventory items with SKU, pricing, and stock levels.
- **Sale**: Transaction records with items and payment details.
- **Customer**: Loyalty and contact information.
- **SyncLog**: Tracking for offline-to-online synchronization.

## UI/UX Design

The system follows the **Indigo-Teal POS Framework** designed in Stitch, emphasizing:
- **Modern Minimalism**: Heavy whitespace and clean layouts.
- **Glassmorphism**: Subtle translucent layers for depth.
- **High Legibility**: Using the Inter font family for optimal readability.
