# Space Rescue

Seis astronautas intentan rescatar a los extraterrestres atrapados antes de que la estación espacial colapse. Unity muestra la partida y Python con Mesa ejecuta la simulación.

## Requisitos

- Unity 6000.6.8f1.
- Python 3.12 o posterior y las dependencias de `requirements.txt`, incluidas Mesa y Flask.

## Iniciar Flask

Desde la carpeta que contiene `app.py` y `requirements.txt`, ejecuta:

```sh
python3 -m venv .venv
source .venv/bin/activate
python -m pip install -r requirements.txt
python app.py
```

Deja Flask activo en `http://127.0.0.1:5001`.

## Ejecutar en Unity

1. Abre la carpeta `Space Rescue` como proyecto de Unity.
2. Abre `Assets/Scenes/SampleScene.unity` y pulsa **Play**.
3. Elige una modalidad en el menú principal.

## Modalidades

- **Random Simulation** — los astronautas eligen acciones al azar.
- **Dijkstra & A* Simulation** — los astronautas planifican sus rutas con Dijkstra y A*.

## Créditos y licencias

- **Modular Space Kit**, de Kenney. CC0 1.0. [Recurso y licencia](https://kenney.nl/assets/modular-space-kit)
- **Spaceship**, de Quaternius. [Modelo](https://poly.pizza/m/xNbtFQwirO) · [CC0 1.0](https://creativecommons.org/publicdomain/zero/1.0/)
- **Astronaut**, de PW Wu. Adaptado en escala y colores del traje. [Modelo](https://poly.pizza/m/erlAEWfFKH3) · [CC BY 3.0](https://creativecommons.org/licenses/by/3.0/)
- **Alien Creature**, de antoine1germ. Adaptado en escala y orientación. [Modelo](https://poly.pizza/m/L0jsnfmLng) · [CC BY 3.0](https://creativecommons.org/licenses/by/3.0/)
- **Asteroid 2**, de J-Toastie. Adaptado en escala, material y efectos. [Modelo](https://poly.pizza/m/yuCzypJ0w4) · [CC BY 3.0](https://creativecommons.org/licenses/by/3.0/)
- **Barlow Semi Condensed**, de The Barlow Project Authors. [SIL OFL 1.1](Space%20Rescue/Assets/UI/Fonts/Barlow-OFL.txt)
- **Liberation Sans**, de Google Corporation y Red Hat, Inc. [SIL OFL 1.1](Space%20Rescue/Assets/TextMesh%20Pro/Fonts/LiberationSans%20-%20OFL.txt)
