import { render, screen } from '@testing-library/react';
import { App } from '../App';

describe('App', () => {
  it('renders title and form fields', () => {
    render(<App />);

    expect(screen.getByText('OrderGenerator')).toBeInTheDocument();
    expect(screen.getByText('Ativo')).toBeInTheDocument();
    expect(screen.getByText('Lado')).toBeInTheDocument();
    expect(screen.getByPlaceholderText('Ex: 100')).toBeInTheDocument();
    expect(screen.getByPlaceholderText('Ex: 10.50')).toBeInTheDocument();
  });
});
