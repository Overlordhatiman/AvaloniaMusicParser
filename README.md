
Amazon Music Playlist & Album Scraper

A .NET application that extracts playlist and album information from Amazon Music using web scraping techniques.
🚀 Features

  + Playlist Extraction: Scrapes playlist details including name, description, cover image, and track list

  +  Album Extraction: Extracts album information with complete track listings

  + SPA Support: Handles Single Page Applications (SPAs) that load content dynamically with JavaScript

  +  Universal Parser: Automatically detects and parses both playlist and album pages

  + WPF UI: Modern Windows desktop interface with real-time display of extracted data

🛠 Technologies Used

  + .NET 6/7/8: Cross-platform framework

  + Puppeteer Sharp: Headless browser automation for JavaScript-rendered content

  + HtmlAgilityPack: HTML parsing and DOM manipulation

  + WPF (Windows Presentation Foundation): Desktop user interface

  +  MVVM Pattern: Model-View-ViewModel architecture for clean code separation

  + XAML: UI markup language for WPF applications

📦 How It Works
Core Components

   ### Headless Browser Automation

   + Uses Puppeteer Sharp to render JavaScript-heavy Amazon Music pages

   + Waits for dynamic content to load before extraction

   + Handles SPA navigation and AJAX requests

  ### HTML Parsing

   + Leverages HtmlAgilityPack for efficient DOM traversal

   +  Implements robust selector strategies with multiple fallbacks

   +  Handles Amazon Music's custom web components (music-image-row, music-detail-header, etc.)

  ### Universal Page Detection

   + Automatically identifies page type (playlist vs album)

   +  Adapts parsing logic based on page structure

   + Handles both URL patterns: /playlists/ and /albums/

Data Extraction

The application extracts the following information:

Playlist/Album Metadata:
   + Name

   +  Description

   + Cover Art URL

   +  Curator information

   + Song count and total duration

Track Information:

   + Song titles

   + Artists

   + Albums

   + Track durations

🎯 Usage

  ### Enter Amazon Music URL: Paste any playlist or album URL from Amazon Music

  ### Click Parse:  The application will:

   +  Launch a headless browser

   +   Wait for content to load

   +  Extract all available information

   +   Display results in the UI

  ### View Results: See the extracted data in a clean, organized layout

🔧 Technical Implementation
Key Classes

   +  Playlist: Main data model containing playlist/album information

   +  Song: Individual track data model

   +  ScraperService: Core scraping logic with Puppeteer Sharp

   +  MainViewModel: MVVM ViewModel handling UI logic

📋 Prerequisites

   +  .NET 8.0 or later

   +  Windows OS (for WPF application)

   +  Internet connection (for accessing Amazon Music)

🚀 Getting Started

   +  Clone the repository

   +  Restore NuGet packages:
    bash

```
dotnet restore
```

Build the project:
bash

```
dotnet build
```

Run the application:
bash

```
dotnet run
```

🔒 Legal Notice

This project is for educational purposes only. Please ensure you comply with:

   +  Amazon Music's Terms of Service

   +  Respect robots.txt directives

   +  Implement appropriate rate limiting
     
   +  Consider caching to avoid excessive requests

📈 Future Enhancements

 + Export functionality (JSON, CSV)

 + Batch processing for multiple URLs

 + Caching mechanism for faster repeated access

 + Additional music service support (Spotify, YouTube Music)

 + Cross-platform version with Avalonia UI
