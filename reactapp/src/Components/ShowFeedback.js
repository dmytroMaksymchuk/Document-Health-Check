import { Collapse } from 'antd';
import parse from 'html-react-parser'
import './ShowFeedback.css'

// props.getFeedback: List of elements, e = {moduleName, score, feedback}
const ShowFeedback = (props) => {
     
    let feedbackModules = []
    let i = 0;

    const unload_feedback = (module_response) => {
        if (module_response.response)
            return module_response.response
        else {
            let feedback = []
            for (const sub of module_response.subModules) {
                feedback.push(unload_feedback(sub))
            }
            return feedback.join("");
        }
    }

    for (var moduleFeedback of props.feedback) {
        feedbackModules.push(
            {
                key: ++i,
                label: (
                    <div className='d-flex flex-row justify-content-between align-items-center'>
                        <span className='h5'>{moduleFeedback.name}</span>
                        <div className="h5">{moduleFeedback.score.toFixed(0)} / 100</div>
                    </div>
                    ),
                children: <div className="box-contents">{parse(unload_feedback(moduleFeedback))}</div>
            })
    }
    
    return (
          <div className='accordContainer'>
            <Collapse items={feedbackModules} defaultActiveKey={['1']} accordion="true"></Collapse>
          </div>
      );
}

export default ShowFeedback