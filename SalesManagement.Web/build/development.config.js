"use strict";

const path = require("path");
const webpack = require('webpack');
const CopyWebpackPlugin = require('copy-webpack-plugin');

var plugins = [];
plugins.push(new webpack.optimize.OccurrenceOrderPlugin());

plugins.push(new webpack.DefinePlugin({
    'process.env': {
        NODE_ENV: '"development"'
    }
}));

plugins.push(new CopyWebpackPlugin([
    {
        from: "./node_modules/moment/min/moment-with-locales.min.js",
        to: "js/vendor/moment.js"
    },
    {
        from: "./node_modules/vue/dist/vue.min.js",
        to: "js/vendor/vue.js"
    },
    {
        from: "./node_modules/jquery/dist/jquery.min.js",
        to: "js/vendor/jquery.js"
    },
    {
        from: "./node_modules/bootstrap/dist/js/bootstrap.min.js",
        to: "js/vendor/bootstrap.js"
    },
    {
        from: "./node_modules/pc-bootstrap4-datetimepicker/build/js/bootstrap-datetimepicker.min.js",
        to: "js/vendor/bootstrap-datetimepicker.js"
    },
    /*
    {
        from: './node_modules/@ckeditor/ckeditor5-build-decoupled-document/build',
        to: 'ckeditor/document'
    },
    {
        from: './node_modules/@ckeditor/ckeditor5-build-inline/build',
        to: 'ckeditor/inline'
    },
    */
    {
        from: "./node_modules/chart.js/dist/Chart.min.js",
        to: "js/vendor/chart.js"
    },
    {
        from: "./node_modules/popper.js/dist/umd/popper.min.js",
        to: "js/vendor/popper.js"
    },
    {
        from: './node_modules/@fortawesome/fontawesome-free/webfonts',
        to: 'fonts/font-awesome'
    },
    {
        from: './src/fonts',
        to: 'fonts'
    },
    {
        from: './src/images',
        to: 'images'
    },
    {
        from: './src/avatars',
        to: 'avatars'
    },
    {
        from: './src/icons',
        to: 'icons'
    }
]));

module.exports = {
    mode: 'development',
    entry: {
        'js/main.js': [
            "./src/js/DSoft.js",
            "./src/js/vendor/core.js"
        ]
    },
    output: {
        path: path.resolve(__dirname, '../assets'),
        filename: "[name]"
    },
    module: {
        rules: [
            {
                test: /\.js$/,
                exclude: /(node_modules|bower_components)/,
                loader: 'babel-loader',
                query: {
                    presets: ['es2015']
                }
            },
            {
                test: /\.vue$/,
                exclude: /(node_modules|bower_components)/,
                loader: 'vue-loader'
            }
        ]
    },
    resolve: {
        alias: {
            'vue$': 'vue/dist/vue.esm.js'
        }
    },
    optimization: {
        minimize: false
    },
    plugins: plugins
};
