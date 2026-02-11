FROM node:20-slim

# Instalar herramientas de compilación por si 'serialport' necesita recompilar en ARM
RUN apt-get update && apt-get install -y python3 make g++ && rm -rf /var/lib/apt/lists/*

WORKDIR /app

# Copiar archivos de dependencias
COPY package*.json ./

# Instalar dependencias
RUN npm install --production

# Copiar el resto del código
COPY . .

# Exponer el puerto
EXPOSE 8080

# Comando de inicio
CMD ["node", "server.js"]
