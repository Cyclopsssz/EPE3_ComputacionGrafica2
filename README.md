EPE3 - Realidad Aumentada

Video Demostrativo
https://drive.google.com/drive/folders/1Dzmy1xxvu71dszgwui_q_AfcaWOcg_v_?usp=drive_link 


1.- Descripción del Entorno Elegido
Para este proyecto se construyó un entorno tridimensional con la temática de **Pradera Montañosa**. 
Utilizando la herramienta nativa *Unity Terrain*, se esculpió una topografía inmersiva delimitada por colinas y montañas perimetrales. El escenario cuenta con múltiples
capas de texturizado (hierba para la llanura y roca para las montañas), además de un trabajo de iluminación y posicionamiento estratégico para la correcta visualización en
dispositivos móviles.

<img width="1172" height="561" alt="Unity_76PyorZcEa" src="https://github.com/user-attachments/assets/a58a20c9-74d9-438a-a5c3-d6ad2891d00e" />

2.- Modelo Mixamo y Animaciones
El entorno es protagonizado por el personaje **"Remy"**, integrado desde la plataforma Mixamo con un esqueleto tipo *Humanoid*. Se implementó un *Animator Controller* en Unity 
para gestionar los siguientes estados de animación:
* **Idle (Reposo):** Animación por defecto que simula la respiración y movimiento natural del personaje al instanciarse.
* **Baile 1:** Primera secuencia coreográfica de interacción.
* **Baile 2:** Segunda secuencia coreográfica  alternativa.

<img width="1172" height="561" alt="Unity_j3hmkLVWhn" src="https://github.com/user-attachments/assets/da53132f-52eb-4206-92ca-d4db45591be5" />

3.- Funcionamiento del Canvas UI
El proyecto cuenta con un sistema de interfaz nativa (*Screen Space - Overlay*) adaptado a pantallas de celular mediante *Canvas Scaler*, dividido en dos escenas:

1. **Menú de Inicio (Escena 0):** Pantalla de bienvenida con la estética del bosque. Cuenta con el botón **Iniciar** (carga la cámara AR y el terreno) y
   el botón **Salir**.
3. **Controles AR (Escena 1):** Interfaz anclada en la zona inferior de la pantalla para controlar a Remy en tiempo real. Contiene los botones **Baile 1**, **Baile 2**
   (para activar las coreografías) y **Detener** (para devolver al personaje a su estado *Idle*).

### Menú Principal:

<img width="293" height="519" alt="Unity_8xuLfXzaU4" src="https://github.com/user-attachments/assets/0059222a-2f42-4024-a288-1ff772c1e402" />

### Interfaz AR:

<img width="292" height="519" alt="Unity_FflLf5Y0B2" src="https://github.com/user-attachments/assets/cc733c38-28e7-4a83-8ae6-b86da9299325" />

4.- Realidad Aumentada y Marcador
La experiencia AR está construida utilizando **AR Foundation**. El sistema utiliza el componente AR Tracked Image Manager para reconocer un marcador 
físico en el mundo real y renderizar sobre él todo el entorno 3D y el personaje.

El marcador oficial configurado en la biblioteca de Unity para este proyecto es el **Logotipo Institucional de IPCHILE**, elegido por ser la alternativa de "Alto Contraste" mas cercana
en el momento.

<img width="655" height="655" alt="Photos_Osx21Hq16j" src="https://github.com/user-attachments/assets/b88b588b-0d41-49f5-b930-2e7629d54a01" />


5.- Instrucciones de Ejecución
Para probar la aplicación en un dispositivo físico, siga estos pasos:
1. Ve a la carpeta /Builds de este repositorio.
2. Descarga el archivo instalador llamado **epe3CGv10.apk**.
3. Transfiere el archivo a un dispositivo Android e instálalo 
4. Abre la aplicación y otorga los permisos de cámara.
5. Presiona el botón **Iniciar** en el menú principal.
6. Apunta la cámara de tu celular a la imagen del marcador mostrada más arriba, ya sea impresa o desde otra pantalla.
7. Haga al personaje bailar de felicidad :)
