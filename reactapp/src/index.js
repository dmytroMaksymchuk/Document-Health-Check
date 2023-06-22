import customTheme from './Utils/custom-theme.json';
import { ConfigProvider } from 'antd';
import { QueryClient, QueryClientProvider, useQuery } from 'react-query'
import React from 'react';
import ReactDOM from 'react-dom/client';
import './index.css';
import App from './Components/App';
import reportWebVitals from './reportWebVitals';
// Bootstrap CSS
import "bootstrap/dist/css/bootstrap.min.css";
// Bootstrap Bundle JS
import "bootstrap/dist/js/bootstrap.bundle.min";

const root = ReactDOM.createRoot(document.getElementById('root'));
const queryClient = new QueryClient();

const testArg = [
  {
    moduleName: "Readability",
    score: 100,
    feedback: "Feadback points ondddddddddddddddd readddddddddddddddddddddddddddddddddddddddddddddddddddddddddddddabilityqqqqqqqqqqqqqqqqqqqqqqqqqqqqqqqqqqqqq"
  },
  {
    moduleName: "Duplication",
    score: 12,
    feedback: "<p><b>this is parsed HTML</b></p>"
  }
]

root.render(
  <QueryClientProvider client={queryClient}>
  <React.StrictMode>
        <ConfigProvider theme={customTheme}>
            <App />
        </ConfigProvider>
  </React.StrictMode>
  </QueryClientProvider>
);

// If you want to start measuring performance in your app, pass a function
// to log results (for example: reportWebVitals(console.log))
// or send to an analytics endpoint. Learn more: https://bit.ly/CRA-vitals
reportWebVitals();
