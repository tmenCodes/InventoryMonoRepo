# Build stage
FROM node:20 AS build

WORKDIR /app

COPY package*.json ./

RUN npm install -f

COPY . .

RUN npm run build 

# Runtime stage
FROM node:20-alpine

WORKDIR /app

COPY --from=build /app/dist ./dist
COPY --from=build /app/package*.json ./

RUN npm install --omit=dev -f

EXPOSE 4000

CMD ["node", "dist/InventoryApp/server/server.mjs"]