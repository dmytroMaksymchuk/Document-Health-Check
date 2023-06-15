import "./SelectModules.css"
import { Switch } from 'antd'

const ModuleFormField = (props) => {
    const module = props.module
    return (
        <div key={module.name} className="d-flex align-items-center justify-content-between my-3">
            <div className="d-flex align-items-center">
                <Switch checked={module.checked} onChange={(e) => props.onCheck(module.name)} />
                <label htmlFor={module.name} className="module-label px-3"><h4 id="textStyle">{module.name}</h4></label>
            </div>
            
            <input type="number" id={module.name + '-value'} name={module.name + '-value'} className="module-input" value={module.value}
                onInput={(e) => props.onWeightChange(module.name, e.target.value) }>
            </input>
        </div>
    );
}

export default ModuleFormField;