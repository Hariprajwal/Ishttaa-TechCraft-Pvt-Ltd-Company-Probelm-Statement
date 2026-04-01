# Use the official Node.js image to build the app
FROM node:24-alpine AS build
WORKDIR /app

# Copy the package.json and package-lock.json to install dependencies
COPY package*.json ./
RUN npm install

# Copy the remaining files and build the app
COPY . .
RUN npm run build

# Use a lightweight NGINX image to serve the frontend
FROM nginx:alpine
COPY --from=build /app/dist /usr/share/nginx/html
# Copy a simple nginx config (optional but good practice)
# COPY nginx.conf /etc/nginx/conf.d/default.conf

# Expose the port the app runs on
EXPOSE 80
CMD ["nginx", "-g", "daemon off;"]
