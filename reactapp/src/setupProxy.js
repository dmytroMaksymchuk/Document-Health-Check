const { createProxyMiddleware } = require('http-proxy-middleware');

const context = [
    "/api/**",
];

module.exports = function (app) {
    const appProxy = createProxyMiddleware(context, {
        target: 'http://localhost:5276',
        changeOrigin: true,
        secure: false
    });

    app.use(appProxy);
};
