import React from 'react';
import ReactDOM from 'react-dom/client';
import './index.css';
import App from './App';
import SelectModules from './SelectModules';
import reportWebVitals from './reportWebVitals';
import { QueryClient, QueryClientProvider } from 'react-query';
import ShowFeedback from './ShowFeedback';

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
    <ShowFeedback feedback={testArg} finalScore="100"/>
  </React.StrictMode>
  </QueryClientProvider>
);

// If you want to start measuring performance in your app, pass a function
// to log results (for example: reportWebVitals(console.log))
// or send to an analytics endpoint. Learn more: https://bit.ly/CRA-vitals
reportWebVitals();
