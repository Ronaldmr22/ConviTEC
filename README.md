# ConviTEC
Proyecto ConviTEC.

El proyecto ConviTEC se basa en la creación de una red de tiendas comunicadas mediante el broker RabbitMQ, las cuales poseen un inventario local propio y cada una maneja sus propios pedidos, comunicándose con otras para definir cambios en el inventario y pedir productos a las otras sedes.

Pasos para iniciar ConviTEC.

1.	Erlang y RabbitMQ:
-	Para la funcionalidad de las sedes, se necesita utilizar Erlang y RabbitMQ, ambos programas obtenibles de manera gratis en los siguientes enlaces:
Erlang: https://www.erlang.org/downloads
RabbitMQ: https://www.rabbitmq.com/docs/download
-	Al tener ambos instalados, se creará una aplicación llamada “RabbitMQ Service – Start”, abrirla para que se inicialice el software en la computadora.
2.	Repositorio
-	Descargar el repositorio utilizado de forma local y abrirlo con un editor de código de confianza, por ejemplo, Visual Studio Code.
3.	Inicialización
-	De forma local, la inicialización es sencilla, se usa desde la terminal del archivo “Backend” el comando “dotnet run –launch-profile SJO”. 
-	Estas tres últimas letras definen cual es la sede que estamos iniciando, por lo tanto, se cambian según la sede necesitada:
LIB: Liberia,
SJO: San José,
LIM: Limón,
ALA: Alajuela.
4.	Conexión entre dispositivos
-	Para la conexión entre distintos dispositivos, se debe abrir el puerto 5672 en el firewall de la computadora que tiene RabbitMQ, para esto, se utiliza como administrador en Windows Powershell el siguiente comando “New-NetFirewallRule -DisplayName "ConviTEC RabbitMQ" -Direction Inbound -Protocol TCP -LocalPort 5672 -Action Allow -Profile Private”.
-	Además, debe crearse un perfil en RabbitMQ con el que la otra computadora pueda iniciar sesión.
-	Para lo anterior, abrir un buscador de confianza y poner http://localhost:15672, en esta página se pedirá usuario y contraseña, entrar como guest, guest.
-	Aquí, ir a la pestaña Admin, dar clic a Add a user, y crear un usuario nuevo, con el tag administrador.
-	Darle clic al usuario recién creado, y en sus permisos, dejar virtual host (/) con “_*” En los tres campos existentes, darle clic a Set permission.
-	Seguidamente, en la otra computadora, se deben hacer los mismos pasos que la inicialización local, solo que antes de escribir el comando run, deben agregarse tres variables:
$env:RabbitMQ__Host = “192.168.xx.xx”  (Este ip se consigue con ipcongif en la consola con RabbitMQ)
$env:RabbitMQ__Usuario = “(Usuario Creado)”
$env:RabbitMQ__Clave = “(Clave Creada)”
