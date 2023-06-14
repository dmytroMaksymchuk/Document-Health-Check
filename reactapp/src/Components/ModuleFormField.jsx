import "./SelectModules.css"

const ModuleFormField = (props) => {
    const module = props.module

    return (
        <div key={module.name} className="d-flex justify-content-between">
            <div>
                <input type="checkbox" id={module.name} name={module.name} value={module.name} className="round-checkbox" />
                <label htmlFor={module.name} className="module-label"><h4 id="textStyle">{module.name}</h4></label>
            </div>
            
            <input type="number" id={module.name + '-value'} name={module.name + '-value'} className="module-input"></input>
        </div>
    );
}

export default ModuleFormField;