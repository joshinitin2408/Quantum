import React from 'react';
import { Button } from 'react-bootstrap';

interface ButtonComponentProps {
    variant: 'success' | 'danger' | 'warning';
    text: string;
    onClick: () => void;
}

const ButtonComponent: React.FC<ButtonComponentProps> = ({ variant, text, onClick }) => {
    return (
        <Button variant={variant} onClick={onClick}>
            {text}
        </Button>
    );
};

export default ButtonComponent;
