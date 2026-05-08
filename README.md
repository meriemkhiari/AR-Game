# AR Game: Nutrition Explorer

An Augmented Reality (AR) application built with Unity and AR Foundation that allows users to place fruit models in their environment and view real-time nutritional information.

## Overview

This project demonstrates the integration of AR plane detection and placement with a dynamic nutrition database. Users can interact with their physical environment to spawn various fruits and learn about their caloric and nutritional content.

## Features

- Augmented Reality Plane Detection: Uses AR Foundation to identify flat surfaces in the real world.
- Interactive Placement: Place high-quality 3D fruit models on detected planes via touch or mouse input.
- Nutrition Database: A built-in repository of nutritional data for various fruits, including:
  - Calories
  - Carbohydrates
  - Fiber
  - Sugar
  - Protein
  - Fat
  - Vitamin C
  - Potassium
- Dynamic UI Popups: Real-time information display when a fruit is placed.
- Plane Detection Toggle: Ability to enable or disable plane visualization for a cleaner AR experience.

## Technical Details

### Prerequisites

- Unity 6 (or compatible version)
- AR Foundation
- ARCore (for Android) or ARKit (for iOS)
- Universal Render Pipeline (URP)

### Core Components

- PlantPlacementManager: Handles the logic for detecting planes and instantiating fruit models.
- FruitNutritionDatabase: Static database containing nutritional information for supported fruits.
- NutritionPopupManager: Manages the UI lifecycle and data binding for nutritional displays.

## Installation

1. Clone the repository:
   ```bash
   git clone https://github.com/meriemkhiari/AR-Game.git
   ```
2. Open the project in Unity Hub.
3. Ensure the necessary AR packages are installed via the Package Manager.
4. Build for your target mobile platform (Android/iOS).

## Supported Fruits

The application currently supports the following fruits:
- Cherries
- Banana
- Orange
- Pineapple
- Watermelon

## Project Structure

- Assets/Scripts: Contains the core C# logic.
- Assets/Prefabs: AR-ready 3D models and UI elements.
- Assets/Scenes: The main AR interaction scene.
- Assets/Settings: URP and XR configuration files.

## License

This project is for educational and demonstration purposes.
