"use strict";

const path = require("path");
const webpack = require('webpack');

var plugins = [];
plugins.push(new webpack.optimize.OccurrenceOrderPlugin());

plugins.push(new webpack.DefinePlugin({
    'process.env': {
        NODE_ENV: '"production"'
    }
}));

module.exports = {
    mode: 'production',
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
        minimize: true
    },
    plugins: plugins
};
